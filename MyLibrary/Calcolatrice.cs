using System.Reflection.Metadata;

namespace MyLibrary
{
    public class Calcolatrice
    {
        private double _value;
        private Calcolatrice(double startValue)
        {
            _value = startValue;
        }
        public static Calcolatrice Start(double numero)
        {
            return new Calcolatrice(numero);
        }
        public Calcolatrice Somma(double numero)
        {
            _value += numero;
            return this;
        }
        public Calcolatrice Sottrai(double numero)
        {
            _value -= numero;
            return this;
        }
        public Calcolatrice Moltiplica(double numero)
        {
            _value *= numero;
            return this;
        }
        public Calcolatrice Dividi(double numero)
        {
            if(_value == 0)
                throw new DivideByZeroException();

            _value /= numero;
            return this;
        }
        public double Risultato()
        {
            return _value;
        }
    }
}
