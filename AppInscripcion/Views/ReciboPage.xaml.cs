using AppInscripcion.Models;

namespace AppInscripcion.Views;

public partial class ReciboPage : ContentPage
{
    Alumno alumnoActual;
    public ReciboPage(Alumno alumno)
	{
		InitializeComponent();
        alumnoActual = alumno;

        GenerarRecibo();
    }

    private async void GenerarRecibo()
    {
        int referencia = new Random().Next(100000, 999999);

        double montoBase = 2500;

        var beca = await App.Database.GetBecaAlumno(alumnoActual.Id);

        int porcentaje = beca != null ? beca.Porcentaje : 0;

        double total = montoBase - (montoBase * porcentaje / 100);

        lblReferencia.Text = "Referencia: " + referencia;
        lblMatricula.Text = "Matricula: " + alumnoActual.Matricula;
        lblNombre.Text = "Nombre: " + alumnoActual.Nombre;
        lblCarrera.Text = "Carrera: " + alumnoActual.Carrera;

        lblMontoBase.Text = "Monto base: $" + montoBase;
        lblBeca.Text = "Beca: " + porcentaje + "%";
        lblTotal.Text = "TOTAL: $" + total;
    }
    private async void OnPagarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PagoPage());
    }
}
