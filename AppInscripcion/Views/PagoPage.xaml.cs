using AppInscripcion.Models;

namespace AppInscripcion.Views;

public partial class PagoPage : ContentPage
{
    Alumno alumnoActual;
    public PagoPage(Alumno alumno)
	{
		InitializeComponent();
        alumnoActual = alumno;
	}
    private async void OnPagarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtNumeroTarjeta.Text) ||
            string.IsNullOrEmpty(txtNombreTitular.Text) ||
            string.IsNullOrEmpty(txtFecha.Text) ||
            string.IsNullOrEmpty(txtCVV.Text))
        {
            await DisplayAlert("Error", "Complete todos los datos de la tarjeta", "OK");
            return;
        }

        await DisplayAlert("Procesando", "Validando tarjeta...", "OK");

        await Task.Delay(2000);

        // Guardar el pago en la base de datos
        var pago = new Pago
        {
            AlumnoId = alumnoActual.Id,
            Fecha = DateTime.Now,
            
        };

        await App.Database.GuardarPago(pago);

        await Navigation.PushAsync(new ConfirmacionPage());
    }
}