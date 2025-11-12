namespace MauiApp02
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnSumarClicked(object? sender, EventArgs e)
        {
            try
            {
                int numero1 = int.Parse(TxtNumero1.Text);
                int numero2 = int.Parse(TxtNumero2.Text);
                int suma = numero1 + numero2;
                lblResultado.Text = $"Resultado: {suma}";
            }

            catch (Exception ex)
            {
                DisplayAlert("Error: ", ex.Message, "OK");
            }
        }
        private void OnRestarClicked(object? sender, EventArgs e)
        {
            try
            {
                int numero1 = int.Parse(TxtNumero1.Text);
                int numero2 = int.Parse(TxtNumero2.Text);
                int resta = numero1 - numero2;
                lblResultado.Text = $"Resultado: {resta}";
            }
            catch (Exception ex)
            {
                DisplayAlert("Error: ", ex.Message, "OK");
            }
        }

        private void OnMultiplicarClicked(object? sender, EventArgs e)
        {
            try
            {
                int numero1 = int.Parse(TxtNumero1.Text);
                int numero2 = int.Parse(TxtNumero2.Text);
                int multiplicacion = numero1 * numero2;
                lblResultado.Text = $"Resultado: {multiplicacion}";
            }
            catch (Exception ex)
            {
                DisplayAlert("Error: ", ex.Message, "OK");
            }
        }

        private void OnDividirClicked(object? sender, EventArgs e)
        {
            try
            {
                int numero1 = int.Parse(TxtNumero1.Text);
                int numero2 = int.Parse(TxtNumero2.Text);

                if (numero2 == 0)
                {
                    DisplayAlert("Error", "No se puede dividir entre 0", "OK");
                    return;
                }

                double division = (double)numero1 / numero2;
                lblResultado.Text = $"Resultado: {division}";
            }
            catch (Exception ex)
            {
                DisplayAlert("Error: ", ex.Message, "OK");
            }
        }

    }
}
