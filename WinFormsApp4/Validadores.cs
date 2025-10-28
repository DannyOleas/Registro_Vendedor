using System.Linq;

public static class Validadores
{
    public static bool ValidarCedula(string cedula)
    {
        if (string.IsNullOrWhiteSpace(cedula) || cedula.Length != 10 || !cedula.All(char.IsDigit))
        {
            return false;
        }

        try
        {
            int digitoVerificador = int.Parse(cedula[9].ToString());
            int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int suma = 0;

            for (int i = 0; i < 9; i++)
            {
                int producto = int.Parse(cedula[i].ToString()) * coeficientes[i];

                suma += (producto >= 10) ? producto - 9 : producto;
            }
            int residuo = suma % 10;

            int resultado = (residuo == 0) ? 0 : 10 - residuo;

            return resultado == digitoVerificador;
        }
        catch
        {
            return false;
        }
    }
}