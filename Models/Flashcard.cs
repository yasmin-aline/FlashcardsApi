namespace FlashcardsApi.Models;

public class Flashcard
{
    public int Id { get; set; }
    public string Palavra { get; set; } = string.Empty;
    public string Traducao { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public DateTime? DataCriacao { get; set; } = DateTime.Today;

    public int EstagioCurva { get; set; } = 0;
    public DateTime NextReviewDate { get; set; } = DateTime.Today;
}