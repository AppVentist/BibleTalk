using BibleTalk.Models;
using BibleTalk.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BibleTalk.ViewModels
{
    // Wrapper um Series für die drei Zeilen der MainPage.
    // Bringt seinen Öffnen-Command selbst mit – dadurch braucht das
    // DataTemplate kein RelativeSource-Binding.
    public partial class SeriesItemViewModel : ObservableObject
    {
        private readonly IReadOnlyList<Topic>? _topics;

        public SeriesItemViewModel(Series series, IReadOnlyList<Topic>? topics = null)
        {
            Series = series;
            _topics = topics;
        }

        public Series Series { get; }

        public string Title => Series.Title;
        public string? Subtitle => Series.Subtitle;
        public string CoverImage => Series.CoverImage;

        [RelayCommand]
        private async Task OpenAsync()
        {
            var query = new Dictionary<string, object> { ["Series"] = Series };
            if (_topics is not null)
                query["Topics"] = _topics;

            await Shell.Current.GoToAsync(nameof(SeriesPage), query);
        }
    }
}
