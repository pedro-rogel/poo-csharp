namespace poo_exercicies.@class.Area
{
    public class Retangulo(double @base, double altura)
    {
        public double Base = @base;
        public double Altura = altura;

        public double CalcularArea()
        {
            return Base * Altura;
        }
    }
}