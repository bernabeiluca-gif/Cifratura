using System.Runtime.CompilerServices;

namespace Cifratura
{
    internal class Program
    {
        static char [] Sostituzione(char[] Alfabeto, char[] N, int k)
        {
            int indF = 0;
            for(int i = 0; i < Alfabeto.Length; i++)
            {
                int indA = 0;
                while(N[i] != Alfabeto[indA])
                {
                    indA++;
                }
                if(indA+k > Alfabeto.Length-1)
                {
                    indF = k - (Alfabeto.Length - 1);
                    N[i]= Alfabeto[indF];
                }
                else
                {
                    N[i] = Alfabeto[indF + k];
                }
            }
            return N;
        }
        static char[] Trasposizione(char[] N, int k)
        {
            char[] VT = new char[N.Length];
            int indF;
            for(int i = 0;i < N.Length;i++)
            {
                if(i+k > N.Length-1)
                {
                    indF=k- (N.Length-i);
                    VT[indF]= N[i];
                }
                else
                {
                    VT[i+k]= N[i];
                }
            }
            return VT;
        }
        static void Main(string[] args)
        {
            int k = 2;
            char[] Alfabeto = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            string Parola;
            Console.WriteLine("Dimmi la parola che vuoi decifrare");
            Parola = Console.ReadLine();
            char[] ParolaArray = Parola.ToCharArray();
            char[] Psostituita=Sostituzione(Alfabeto,ParolaArray,k);
            Console.WriteLine("Questa è la parola sostituita");
            for(int i = 0; i<Psostituita.Length;i++)
            {
                Console.Write(Psostituita[i]);
            }
            Console.WriteLine();
            char[] Ptraslazione=Trasposizione(Psostituita,k);
            Console.WriteLine("Questa è la parola trascritta");
            for (int i = 0;i<Ptraslazione.Length;i++)
            {
                Console.Write(Ptraslazione[i]);
            }
        }
    }
}
