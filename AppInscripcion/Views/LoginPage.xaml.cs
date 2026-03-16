namespace AppInscripcion.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void OnEntrarClicked(object sender, EventArgs e)
    {
        string matricula = txtMatricula.Text;

        var alumno = await App.Database.GetAlumnoPorMatricula(matricula);

        if (alumno == null)
        {
            await DisplayAlert("Error", "Alumno no encontrado", "OK");
            return;
        }

        await Navigation.PushAsync(new AlumnoPage2(alumno));
    }
}