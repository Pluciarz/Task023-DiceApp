using StringToolsLibrary;

namespace konsolowa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Podaj ciąg znaków:");
            string? input = Console.ReadLine();
            Console.WriteLine($"Liczba samogłosek: {StringTools.CountVowels(input)}");
            Console.WriteLine($"Ciąg bez duplikatów: {StringTools.DeleteDuplicates(input)}");
        }
    }
}
