namespace FattorialeDecrescente
{
    internal class Program
    {
        static int Fattoriale(int n)
        {
            int F = 1;

            for (int i = 1; i <= n; i++)
            {

                F = F * i;

            }
            return F;

        }

        static int Somma(int n)
        {
            int S = 0;
            for(int i = n; i >= 1; i--)
            {
                S = Fattoriale(i);
            }
            return S;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Fattoriale(5));
        }
    }
}
