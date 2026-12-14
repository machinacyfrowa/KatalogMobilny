
using System.Collections.ObjectModel;

namespace KatalogMobilny;

public partial class ProductListPage : ContentPage
{
	private ObservableCollection<Produkt> produkty = new ObservableCollection<Produkt>
    {
        new Produkt("Procesor AMD Ryzen 5", 899, "Procesory", 4),
        new Produkt("Karta graficzna RTX 4060", 1649, "Karty graficzne", 0),
        new Produkt("Pamięć RAM 16 GB", 229, "Pamięci RAM", 12),
        new Produkt("Dysk SSD 1 TB", 349, "Dyski SSD", 7)
    };
    public ProductListPage()
	{
		InitializeComponent();
        ProductCollectionView.ItemsSource = produkty;
        ProductCountLabel.Text = $"Produktów: {produkty.Count}";
    }

    private /*async*/ void ProductSelected(object sender, SelectionChangedEventArgs e)
    {
        //if(e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
        //{
        //    await DisplayAlertAsync("Wybrano", 
        //                            $"Wybrano produkt: {selectedProduct.Nazwa}", 
        //                            "OK");
        //}
        if(e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
        {
            SelectedProductLabel.Text = $"Wybrano produkt: {selectedProduct.Nazwa}";
        }
        else
        {
            SelectedProductLabel.Text = "Wybrany produkt: Brak";
        }
    }

    private void AddProduct(object sender, EventArgs e)
    {
        int licznik = produkty.Count + 1;
        produkty.Add(new Produkt($"Nowy produkt {licznik}", 0, "Kategoria", 0));
        RefreshCounter();
    }
    private void RefreshCounter()
    {
        ProductCountLabel.Text = $"Produktów: {produkty.Count}";    
    }

    private void RemoveProduct(object sender, EventArgs e)
    {
        //jeżeli zaznaczona pozycja jest instancja klasy produkt
        if(ProductCollectionView.SelectedItem is Produkt selectedProduct)
        {
            //możemy ją usunąć z ObservableCollection
            produkty.Remove(selectedProduct);
            RefreshCounter();          
        }
        else
        {
            //jeżeli nie to wyswietlmy stosowny komunikat
            //DisplayAlert jest przestarzały ale na ten jeden raz zostanie
            DisplayAlert("Usuń", "Najpierw wybierz produkt z listy", "OK");
        }     
    }

    private void EditProduct(object sender, EventArgs e)
    {
        //to jest tylko na test żeby pokazać - zwieksza cene produktu o 10 złotych
        if (ProductCollectionView.SelectedItem is Produkt selectedProduct)
        {
            selectedProduct.Cena += 10;

        }
    }
    //async void można używać w event handlerach,
    //ale nie jest to zalecane w innych przypadkach,
    //ponieważ nie pozwala na prawidłowe obsłużenie wyjątków.
    private async void NewProduct(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NewProductPage));
    }
}