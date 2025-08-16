using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras;

public partial class MainPage : ContentPage
{
    public ObservableCollection<string> Compras { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Compras = new ObservableCollection<string>
        {
            "Arroz",
            "Feijão",
            "Macarrão"
        };

        BindingContext = this;
    }

    private void AdicionarItem(object sender, EventArgs e)
    {
        Compras.Add("Novo item " + (Compras.Count + 1));
    }

    private void RemoverItem(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem &&
            swipeItem.BindingContext is string item)
        {
            Compras.Remove(item);
        }
    }
}
