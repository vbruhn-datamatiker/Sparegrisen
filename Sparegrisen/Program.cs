namespace Sparegrisen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sparegrisen");
            Console.WriteLine("Hvor hurtigt kan din opsparing vokse?");

            Console.WriteLine("Hvor meget ønsker du at indsætte på din konto?: ");

            //Angiv brugerinput
            double amount = double.Parse(Console.ReadLine());

            Console.WriteLine($"Du har valgt at indsætte {amount} DDK");

            Console.WriteLine("Angiv den rente din bank giver:");

            //interest = rente
            double interest = double.Parse(Console.ReadLine());

            Console.WriteLine($"Du har angivet renten til at være {interest}");

            Console.WriteLine("Hvor mange år ønsker du at lade pengene stå? ");
            double years = double.Parse(Console.ReadLine());

            Console.WriteLine($"Du vil lade pengene stå i {years} år. ");
            Thread.Sleep(2000);

            Console.WriteLine("Her ser du hvor meget din opsparing vokser pr. år: ");

            /* Renteformel
             * Kn = K0 * (1 + r)^n
             * K0 = beløb, r = rente, n = år
             * f.eks ved en rente på 4.5% = (4.5/100) = 0.045
             * Kn = (2000 (1+0.045))
             */

            //Omberegner rente
            double rate = interest / 100;

            for (int i = 0; i < years; i++)
            {
                //Overskriv eller tilegn amount en ny værdi
                amount = (amount * (1 + rate));
                Console.WriteLine($"Efter {i + 1} antal år har du opsparet {amount} DKK ");
            }
        }
    }
}
