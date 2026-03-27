namespace valamicskeá
{
    internal class Program
    {
        static void Main()
        {
            // Ez a sor automatikusan megkeresi a te felhasználói mappádat (C:\Users\sdavi)
            string felhasznaloMappa = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string utvonal = Path.Combine(felhasznaloMappa, "Downloads");

            if (!Directory.Exists(utvonal))
            {
                Console.WriteLine($"A mappa nem található itt: {utvonal}");
            }
            else
            {
                string[] fajlok = Directory.GetFiles(utvonal);
                Console.WriteLine($"Szia sdavi! {fajlok.Length} fájlt találtam a Letöltésekben.");

                // ... (itt jön a többi kód, amit az előbb írtam: foreach, switch, stb.)

                // A kód legvégére, a 'Kész!' üzenet után pedig tedd be ezt:
            }

            Console.WriteLine("\nNyomj meg egy gombot a kilépéshez...");
            Console.ReadKey();
        }
    }
}
