using constantin_patrick_Lab11.Data;

namespace constantin_patrick_Lab11;

public partial class App : Application
{
    public static ShoppingListDatabase Database { get; private set; } = default!;

    public App()
    {
        InitializeComponent();
        Database = new ShoppingListDatabase(new RestService());
        MainPage = new NavigationPage(new ListEntryPage());
    }
}
