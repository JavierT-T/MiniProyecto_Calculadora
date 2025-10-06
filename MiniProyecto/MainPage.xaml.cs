namespace MiniProyecto;

public partial class MainPage : ContentPage
{
    private double Num;
    private string operador;
    private bool resul = true;

    public MainPage()
    {
        InitializeComponent();
    }
    private void Num_Clicked(object sender, EventArgs e)
    {
        Button button = sender as Button;
        string input = button.Text;

        if (resul || Resultado.Text == "0")
        {
            Resultado.Text = input;
            resul = false;
        }
        else
        {
            Resultado.Text += input;
        }
    }
    private void Decimal_Clicked(object sender, EventArgs e)
    {
      
        if (!Resultado.Text.Contains(","))
        {
            Resultado.Text += ",";
            resul = false; 
        }
    }

    private void Limpial_Clicked(object sender, EventArgs e)
    {
        Resultado.Text = "0";
        Num = 0;
        operador = null;
        resul = true;
    }
    private void Borrar_Clicked(object sender, EventArgs e)
    {
        if (Resultado.Text.Length > 1 && !resul)
        {
            Resultado.Text = Resultado.Text.Remove(Resultado.Text.Length - 1);
        }
        else
        {
            Resultado.Text = "0";
            resul = true;
        }
    }
    private void Operador_Clicked(object sender, EventArgs e)
    {
        Button button = sender as Button;
        string buttonText = button.Text;
 
        if (buttonText == "=")
        {
            EjecutarOperacion();
            operador = null;
        }
        else
        {
            if (operador != null)
            {
                EjecutarOperacion();
            }

            if (double.TryParse(Resultado.Text, out Num))
            {
                operador = buttonText; 
                resul = true;        
            }
        }
    }
    private void EjecutarOperacion()
    {
        if (operador == null)
            return;

        if (double.TryParse(Resultado.Text, out double Num2))
        {
            double resultado = 0;
            switch (operador)
            {
                case "+": resultado = Num + Num2; 
                    break;
                case "-": resultado = Num - Num2;
                    break;
                case "x": resultado = Num * Num2; 
                    break;
                case "/":

                    if (Num2 != 0)
                        resultado = Num / Num2;
                    else
                    {
                        Resultado.Text = "Error";
                        operador = null;
                        resul = true;
                        return;
                    }
                    break;
                case "%": resultado = Num / 100;
                    break;
                default: return;
            }
            Resultado.Text = resultado.ToString();
            Num = resultado; 
            resul = true;
        }
    }
}