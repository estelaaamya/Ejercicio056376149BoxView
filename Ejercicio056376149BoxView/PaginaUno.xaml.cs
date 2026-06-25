namespace Ejercicio056376149BoxView;

public partial class PaginaUno : ContentPage
{
	public PaginaUno()
	{
		InitializeComponent();

	}

	private void Button_Clicked(object sender, EventArgs e)
	{
		Navigation.PushAsync(new PaginaDos());
	}
}