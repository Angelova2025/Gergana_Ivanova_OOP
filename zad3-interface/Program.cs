namespace zad3_interface
{
     class Program
    {
        static void Main()
        {
            IReward coin = new Coin();
            IReward crystal = new Crystal();

            int total = 2 * coin.GetPoints() + crystal.GetPoints();
            Console.WriteLine($"Общо точки: {total}");
        }
    }
}
