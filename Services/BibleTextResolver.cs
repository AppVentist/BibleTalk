using BibleTalk.Models;
using BibleTalk.ViewModels;

namespace BibleTalk.Services
{
    // Löst die "passages"-Angaben einer Menge von Schritten in echten Bibeltext
    // auf. Lag früher im QuestionsViewModel - jetzt geteilt, damit die
    // Jüngerschaft (und später der Hauskreis) den Cache-Mechanismus nicht
    // nachbauen müssen.
    public interface IBibleTextResolver
    {
        Task LoadAsync(IEnumerable<BibleStepViewModel> steps);
    }

    public class BibleTextResolver : IBibleTextResolver
    {
        private readonly IBibleService _bibleService;

        public BibleTextResolver(IBibleService bibleService)
        {
            _bibleService = bibleService;
        }

        public async Task LoadAsync(IEnumerable<BibleStepViewModel> steps)
        {
            var stepsToLoad = steps.Where(s => s.Passages.Count > 0 ||
                s is QuestionStepViewModel { ParallelReferences.Count: > 0 }).ToList();

            foreach (var step in stepsToLoad)
                step.IsLoadingBibleText = step.Passages.Count > 0;

            // Mehrere Schritte teilen sich oft denselben Block, deshalb wird
            // pro Stelle nur einmal nachgeschlagen.
            var cache = new Dictionary<string, BiblePassage?>(StringComparer.OrdinalIgnoreCase);

            async Task<IReadOnlyList<BiblePassage>> ResolveAsync(IReadOnlyList<string> references)
            {
                var resolved = new List<BiblePassage>();
                foreach (var reference in references)
                {
                    if (!cache.TryGetValue(reference, out var passage))
                    {
                        passage = await _bibleService.GetPassageAsync(reference);
                        cache[reference] = passage;
                        if (passage is null)
                            System.Diagnostics.Debug.WriteLine(
                                $"Bibelstelle nicht auflösbar: \"{reference}\"");
                    }

                    if (passage is not null)
                        resolved.Add(passage);
                }
                return resolved;
            }

            try
            {
                foreach (var step in stepsToLoad)
                {
                    if (step.Passages.Count > 0)
                    {
                        step.ApplyPassages(await ResolveAsync(step.Passages), _bibleService.TranslationName);
                        step.IsLoadingBibleText = false;
                    }

                    if (step is QuestionStepViewModel { ParallelReferences.Count: > 0 } question)
                    {
                        question.TranslationName = _bibleService.TranslationName;
                        question.ParallelPassages = await ResolveAsync(question.ParallelReferences);
                    }
                }
            }
            catch (Exception ex)
            {
                // Der Aufrufer startet diese Methode bewusst ohne await.
                // Eine Ausnahme waere hier sonst niemand mehr zugeordnet und
                // wuerde als unbeobachtete Task-Ausnahme enden.
                System.Diagnostics.Debug.WriteLine($"Bibeltexte laden fehlgeschlagen: {ex}");
            }
            finally
            {
                foreach (var step in stepsToLoad)
                    step.IsLoadingBibleText = false;
            }
        }
    }
}
