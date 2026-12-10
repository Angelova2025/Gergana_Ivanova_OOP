namespace zad2_inteface
{
     class Program
    {
        static void Main()
        {
            IDelivery bicycle = new BisycleDelivery();
            IDelivery car = new CarDelivery();
            bicycle.Deliver("ул. Роза 5");
            car.Deliver("ул. Липа 12");
        }
    }
}
