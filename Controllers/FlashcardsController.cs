using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using FlashcardsApi.Data;
using FlashcardsApi.Models;
using FlashcardsApi.Services;

namespace FlashcardsApi.Controllers;

[ApiController]
[Route("flashcards")]
public class FlashcardsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly SpacedRepetitionService _service;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public FlashcardsController(AppDbContext context, SpacedRepetitionService service, IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _context = context;
        _service = service;
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    [HttpPost]
    public async Task<IActionResult> Criar(Flashcard novoCard)
    {
        var duplicado = await _context.Flashcards.AnyAsync(c =>
            c.Categoria == novoCard.Categoria &&
            c.Palavra.ToLower() == novoCard.Palavra.ToLower());

        if (duplicado)
        {
            return Conflict(new { mensagem = "Já existe um card com essa palavra nessa categoria." });
        }

        _context.Flashcards.Add(novoCard);
        await _context.SaveChangesAsync();
        return Ok(novoCard);
    }

    [HttpGet("hoje")]
    public async Task<IActionResult> ListarHoje()
    {
        var hoje = DateTime.Today;
        var cards = await _context.Flashcards
            .Where(f => f.NextReviewDate <= hoje)
            .ToListAsync();
        return Ok(cards);
    }

    [HttpGet]
    public async Task<IActionResult> ListarTodos()
    {
        var cards = await _context.Flashcards.ToListAsync();
        return Ok(cards);
    }

    [HttpPost("{id}/revisar")]
    public async Task<IActionResult> Revisar(int id, RevisarRequest request)
    {
        var card = await _context.Flashcards.FindAsync(id);
        if (card == null) return NotFound();

        _service.Revisar(card, request.Acertou);
        await _context.SaveChangesAsync();
        return Ok(card);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Editar(int id, Flashcard cardEditado)
    {
        var card = await _context.Flashcards.FindAsync(id);
        if (card == null) return NotFound();

        card.Palavra = cardEditado.Palavra;
        card.Traducao = cardEditado.Traducao;
        await _context.SaveChangesAsync();
        return Ok(card);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var card = await _context.Flashcards.FindAsync(id);
        if (card == null) return NotFound();

        _context.Flashcards.Remove(card);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("categoria/{nome}")]
    public async Task<IActionResult> ExcluirCategoria(string nome)
    {
        var cards = await _context.Flashcards.Where(c => c.Categoria == nome).ToListAsync();
        if (cards.Count == 0) return NotFound();

        _context.Flashcards.RemoveRange(cards);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("relatorio")]
    public async Task<IActionResult> GerarRelatorio()
    {
        var todos = await _context.Flashcards.ToListAsync();
        var seteDiasAtras = DateTime.Today.AddDays(-7);
        var categorias = todos.Select(c => c.Categoria).Distinct()
            .OrderBy(c => c == "Profissional" ? 0 : 1)
            .ToList();

        var payload = new
        {
            dataGeracao = DateTime.Today.ToString("yyyy-MM-dd"),
            dataFormatada = DateTime.Today.ToString("dd/MM/yyyy"),
            totalGeral = todos.Count,
            metaTotal = 345,
            categorias = categorias.Select(cat => new
            {
                nome = cat,
                prioridade = cat == "Profissional",
                total = todos.Count(c => c.Categoria == cat),
                novosEssaSemana = todos.Count(c => c.Categoria == cat && c.DataCriacao.HasValue && c.DataCriacao.Value >= seteDiasAtras),
                metaSemanal = 15,
                cards = todos.Where(c => c.Categoria == cat)
                    .OrderBy(c => c.Palavra)
                    .Select(c => new { c.Palavra, c.Traducao })
                    .ToList()
            })
        };

        var client = _httpClientFactory.CreateClient();
        var url = _config["GoogleScriptUrl"];
        var resposta = await client.PostAsJsonAsync(url, payload);
        var resultado = await resposta.Content.ReadAsStringAsync();

        return Content(resultado, "application/json");
    }
}

public class RevisarRequest
{
    public bool Acertou { get; set; }
}