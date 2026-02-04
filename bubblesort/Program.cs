namespace Sortowanie
{
    
    public static class Dane
    {
        public static int[] Tablica = { 5, 3, 8, 1, 2 };
    }

    public static class BubbleSort
    {
        public static void Sort(int[] tablica)
        {
            for (int i = 0; i < tablica.Length - 1; i++)
            {
                for (int j = 0; j < tablica.Length - 1 - i; j++)
                {
                    if (tablica[j] > tablica[j + 1])
                    {
                        int temp = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = temp;
                    }
                }
            }
        }
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            BubbleSort.Sort(Dane.Tablica);
            System.Console.WriteLine(string.Join(", ", Dane.Tablica));
        }
    }
}
