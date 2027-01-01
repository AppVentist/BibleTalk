using BibleTalk.ViewModels;
namespace BibleTalk.Views;
public partial class TopicCatalogPage : ContentPage
{
    public TopicCatalogPage(TopicCatalogViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
}
