using System;

class Program
{
    static void Main()
    {
        int tanlov;

        do
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("          MY PORTFOLIO");
            Console.WriteLine("================================");
            Console.WriteLine("1. CINEMA TICKET");
            Console.WriteLine("2. EKUB");
            Console.WriteLine("3. AGE VERIFIER");
            Console.WriteLine("4. MODULAR KALKULYATOR");
            Console.WriteLine("0. FINAL");
            Console.WriteLine("================================");

            Console.Write("Tanlovni kiriting: ");

            if (!int.TryParse(Console.ReadLine(), out tanlov))
            {
                Console.WriteLine("Iltimos, raqam kiriting!");
                continue;
            }

            switch (tanlov)
            {
                case 1:
                    Console.WriteLine("\nCINEMA TICKET");
                    Console.WriteLine("Kinoteatr chiptasini yaratib beradi.");
                    break;

                case 2:
                    Console.WriteLine("\nEKUB");
                    Console.WriteLine("Ikki sonning eng katta umumiy bo'luvchisini topadi.");
                    break;

                case 3:
                    Console.WriteLine("\nAGE VERIFIER");
                    Console.WriteLine("Foydalanuvchining yoshini aniqlaydi.");
                    break;

                case 4:
                    Console.WriteLine("\nMODULAR KALKULYATOR");
                    Console.WriteLine("Sonlar ustida matematik amallar bajaradi.");
                    break;

                case 0:
                    Console.WriteLine("\nDastur yakunlandi!");
                    break;

                default:
                    Console.WriteLine("Noto'g'ri tanlov! Qaytadan urinib ko'ring.");
                    break;
            }

        } while (tanlov != 0);
    }
}
