namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal smallCarpetPrice = 25m;
            const decimal largeCarpetPrice = 35m;
            const decimal taxRate = 0.06m;
            const int validDays = 30;
            Console.WriteLine("Estimate for carpet cleaning service");
            Console.Write("Number of small carpets: ");
            int smallCarpets = int.Parse(Console.ReadLine());
            Console.Write("Number of large carpets: ");
            int largeCarpets = int.Parse(Console.ReadLine());
            decimal cost = (smallCarpets * smallCarpetPrice) + (largeCarpets * largeCarpetPrice);
            decimal tax = cost * taxRate;
            decimal totalEstimate = cost + tax;
            Console.WriteLine($"Price per small room: ${smallCarpetPrice}");
            Console.WriteLine($"Price per large room: ${largeCarpetPrice}");
            Console.WriteLine($"Cost: ${cost}");
            Console.WriteLine($"Tax: ${tax}");
            Console.WriteLine("==================================");
            Console.WriteLine($"Total estimate: ${totalEstimate}");
            Console.WriteLine($"This estimate is valid for {validDays} days");`
              
        }
    }
}
