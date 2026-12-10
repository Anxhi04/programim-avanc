
using System;

namespace WinFormsApp1
{
    public class Calculator
    {
        // Mbledhja
        public decimal Shto(decimal a, decimal b)
        {
            return a + b;
        }

        // Zbritja
        public decimal Zbrit(decimal a, decimal b)
        {
            return a - b;
        }

        // Shumezimi
        public decimal Shumezo(decimal a, decimal b)
        {
            return a * b;
        }

        // Pjesetimi
        public decimal Pjesto(decimal a, decimal b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException(
                    "Nuk lejohet pjesetimi me zero!"
                );
            }

            return a / b;
        }

        // Perqindja
        public decimal Perqindje(decimal a)
        {
            return a / 100m;
        }

        // Rrenja katrore
        public decimal RrenjaKatrore(decimal a)
        {
            if (a < 0)
            {
                throw new ArithmeticException(
                    "Nuk mund te llogaritet rrenja e nje numri negativ!"
                );
            }

            return (decimal)Math.Sqrt((double)a);
        }

        // Katrori i numrit
        public decimal Katrori(decimal a)
        {
            return a * a;
        }

        // Ndryshimi i shenjes
        public decimal NdryshoShenjen(decimal a)
        {
            return -a;
        }
        // Inversi i numrit
        public decimal Inversi(decimal a)
        {
            if (a == 0)
            {
                throw new DivideByZeroException(
                    "Nuk mund te llogaritet 1/0!"
                );
            }

            return 1m / a;
        }

    }
}
