namespace Cifrario_Vigenere
{
    internal class Program
    {
        static string CifrariVigenere(string frase, string chiave, string alfabeto)
        {
            
            string risultato = " ";
            string[] fraseSenzaSpazi = frase.Split(' ');
            string fraseAttaccata = string.Join("", fraseSenzaSpazi);
            frase = frase.ToLower();
            char[] f = frase.ToCharArray();
            char[] k = chiave.ToCharArray();
            char nuovaFrase;
            int sommaPosizioni = 0;
            for (int i = 0; i < fraseAttaccata.Length; i++)
            {
                int indexFrase = alfabeto.IndexOf(frase[i]);
                int indexChiave = alfabeto.IndexOf(chiave[i]);
                sommaPosizioni = indexFrase + indexChiave + 1;
                
                nuovaFrase = alfabeto[sommaPosizioni];
                risultato += nuovaFrase;     
            }
            

            risultato = "la frase cifrata è: " + risultato;
            return risultato;




        }
        static void Main(string[] args)
        {
            Console.WriteLine("Progetto Cifrario Vingere 10/02/2026");
            Console.WriteLine("inserisci una frase");
            string frase = Console.ReadLine();
            Console.WriteLine("dammi una parola come chiave");
            string chiave = Console.ReadLine();
            string alfabeto = "abcdfghijklmnopqrstuvwxyz" ;
            string risultato = CifrariVigenere(frase, chiave, alfabeto);
            Console.WriteLine();
            Console.WriteLine(risultato);




        }
    }
}

