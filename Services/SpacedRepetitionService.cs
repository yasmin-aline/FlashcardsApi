using FlashcardsApi.Models;

namespace FlashcardsApi.Services;

public class SpacedRepetitionService
{
    private static readonly int[] IntervalosDias = { 1, 7, 30 };

    public void Revisar(Flashcard card, bool acertou)
    {
        if (acertou)
        {
            card.EstagioCurva = Math.Min(card.EstagioCurva + 1, IntervalosDias.Length - 1);
        }
        else
        {
            card.EstagioCurva = 0;
        }

        int dias = IntervalosDias[card.EstagioCurva];
        card.NextReviewDate = DateTime.Today.AddDays(dias);
    }
}