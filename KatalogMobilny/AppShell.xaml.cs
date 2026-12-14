namespace KatalogMobilny
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //zarejestujemy sobie stronę nowego produktu
            Routing.RegisterRoute(nameof(NewProductPage), typeof(NewProductPage));
        }
    }
}
