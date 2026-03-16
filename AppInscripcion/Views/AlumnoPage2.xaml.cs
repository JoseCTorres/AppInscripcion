using AppInscripcion.Models;

namespace AppInscripcion.Views;

public partial class AlumnoPage2 : ContentPage
{
    Alumno alumnoActual;
    public AlumnoPage2(Alumno alumno)
	{
		InitializeComponent();
        alumnoActual = alumno;

        CargarDatos();
    }

    private async void CargarDatos()
    {
        lblNombre.Text = "Nombre: " + alumnoActual.Nombre;
        lblCarrera.Text = "Carrera: " + alumnoActual.Carrera;
        lblSemestre.Text = "Semestre: " + alumnoActual.Semestre;
        lblTipoIngreso.Text = "Tipo ingreso: " + alumnoActual.TipoIngreso;

        bool bloqueado = false;
        string mensaje = "No es posible generar el recibo.\n\n";

        // BECA
        var beca = await App.Database.GetBecaAlumno(alumnoActual.Id);

        if (beca != null)
            lblBeca.Text = "Beca: " + beca.Porcentaje + "%";
        else
            lblBeca.Text = "Beca: Ninguna";


        // ADEUDO
        var adeudo = await App.Database.GetAdeudoAlumno(alumnoActual.Id);

        if (adeudo != null)
        {
            lblAdeudo.Text = "Adeudos: " + adeudo.Descripcion;
            bloqueado = true;
            mensaje += "• Tiene adeudos administrativos\n";
        }
        else
        {
            lblAdeudo.Text = "Adeudos: Ninguno";
        }


        // MATERIA BLOQUEADA
        var materia = await App.Database.GetMateriaBloqueada(alumnoActual.Id);

        if (materia != null)
        {
            lblMaterias.Text = "Materias bloqueadas: " + materia.NombreMateria;
            bloqueado = true;
            mensaje += "• Tiene materias bloqueadas\n";
        }
        else
        {
            lblMaterias.Text = "Materias bloqueadas: Ninguna";
        }

        mensaje += "\nFavor de acudir a Servicios Escolares.";

        // BLOQUEAR BOTON
        if (bloqueado)
        {
            btnGenerarRecibo.IsEnabled = false;
            btnGenerarRecibo.BackgroundColor = Colors.Gray;

            await DisplayAlert("Acceso bloqueado", mensaje, "OK");
        }
    }

    private async void OnGenerarReciboClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReciboPage(alumnoActual));
    }
}

