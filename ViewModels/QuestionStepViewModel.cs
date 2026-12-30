using BibleTalk.Models;
using BibleTalk.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BibleTalk.ViewModels
{
    // Eine EINZELNE Frage im Fokus-Modus.
    // Die JSON gruppiert Fragen in Blöcken (ein Block = ein Bibelabschnitt mit
    // mehreren Fragen unterschiedlicher Typen). Für den Fokus-Modus
    // wird diese Struktur flachgeklopft: jede Frage wird ein eigener Schritt,
    // trägt aber den Kontext ihres Blocks (Abschnitt, Bibelstelle, Text) mit.
    //
    // Bibeltext-Karte und Notizfeld stecken in BibleStepViewModel.
    public partial class QuestionStepViewModel : BibleStepViewModel
    {
        public QuestionStepViewModel(
            int number,
            int sectionNumber,
            string sectionLabel,
            string? bibleReference,
            string? bibleText,
            IReadOnlyList<string> passages,
            QuestionKind kind,
            string text,
            INoteService? notes = null,
            string? noteKey = null,
            string? notePrompt = null,
            bool showNote = false)
            : base(
                  bibleText, passages, notes, noteKey,
                  kind == QuestionKind.Conclusion ? "Wofür möchtest du danken und bitten?" : notePrompt,
                  showNote)
        {
            Number = number;
            SectionNumber = sectionNumber;
            SectionLabel = sectionLabel;
            BibleReference = bibleReference;
            Kind = kind;
            Text = text;
        }

        // Fortlaufende Nummer über alle Fragen des Themas hinweg.
        public int Number { get; }

        public int SectionNumber { get; }
        public bool IsFirstInSection { get; init; }
        public string SectionLabel { get; }
        public string? BibleReference { get; }

        public QuestionKind Kind { get; }
        public string Text { get; }

        public IReadOnlyList<string> ImpulseAnswers { get; init; } = [];
        public bool HasImpulseAnswers => ImpulseAnswers.Count > 0;
        public Color QuestionCardTextColor => Kind == QuestionKind.Application ? Colors.Black : Colors.White;

        [ObservableProperty]
        private bool isImpulseAnswersExpanded;

        [RelayCommand]
        private void ToggleImpulseAnswers() => IsImpulseAnswersExpanded = !IsImpulseAnswersExpanded;

        public IReadOnlyList<string> TheologicalKeyPoints { get; init; } = [];
        public bool HasTheologicalKeyPoints => TheologicalKeyPoints.Count > 0;

        [ObservableProperty]
        private bool isTheologicalKeyPointsExpanded;

        [RelayCommand]
        private void ToggleTheologicalKeyPoints() =>
            IsTheologicalKeyPointsExpanded = !IsTheologicalKeyPointsExpanded;

        public IReadOnlyList<string> ParallelReferences { get; init; } = [];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasParallelPassages))]
        private IReadOnlyList<BiblePassage> parallelPassages = [];

        public bool HasParallelPassages => ParallelPassages.Count > 0;

        [ObservableProperty]
        private bool isParallelTextExpanded;

        [RelayCommand]
        private void ToggleParallelText() => IsParallelTextExpanded = !IsParallelTextExpanded;

        // Kopfzeile über der Frage, z. B. "Abschnitt 2 · Anwendungsfrage"
        public string SectionHeader => $"Abschnitt {SectionNumber} · {KindLabel}";

        public string KindLabel => Kind switch
        {
            QuestionKind.Application => "Anwendungsfrage",
            QuestionKind.Added => "Zusatzfrage",
            QuestionKind.Conclusion => "Abschlussfrage",
            _ => "Gesprächsfrage"
        };

        // Farbcode je Fragentyp
        public Color KindColor => Kind switch
        {
            QuestionKind.Application => Color.FromArgb("#D97706"),
            QuestionKind.Added => Color.FromArgb("#6E6E6E"),
            QuestionKind.Conclusion => Color.FromArgb("#2E654B"),
            _ => Color.FromArgb("#2E5797")
        };

        public string ReferenceDisplay => Kind switch
        {
            QuestionKind.Conclusion => "Dank & Fürbitte",
            _ when string.IsNullOrWhiteSpace(BibleReference) => SectionLabel,
            _ => BibleReference!
        };
        //public bool ShowsBibleReference => Kind != QuestionKind.Conclusion;

        //// Die Blocküberschrift enthält meist schon die Bibelstelle.
        //// Nur wenn ein eigenes bibleReference-Feld gefüllt ist, hat es Vorrang.
        //public string ReferenceDisplay =>
        //    string.IsNullOrWhiteSpace(BibleReference) ? SectionLabel : BibleReference!;

        // Kurzform des Fragentyps - Bestandteil des Notiz-Schlüssels
        public static string KindKey(QuestionKind kind) => kind switch
        {
            QuestionKind.Application => "a",
            QuestionKind.Added => "z",
            QuestionKind.Conclusion => "c",
            _ => "b"
        };
    }

    public enum QuestionKind
    {
        Bible,
        Application,
        Added,
        Conclusion
    }
}
