namespace AppInscripcion.Views;

public partial class ConfirmacionPage : ContentPage
{
	public ConfirmacionPage()
	{
		InitializeComponent();
	}
    private async void OnFinalizarClicked(object sender, EventArgs e)
    {
       
        await Navigation.PopToRootAsync();
    }
}