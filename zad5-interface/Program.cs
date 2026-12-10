namespace zad5_interface
{
     class Program
    {
        static void Main()
        {
            IRobot[] robots =
            {
                new CleaningRobot("Роби"),
                new LibraryRobot("Бук"),
                new CleaningRobot("Искра")
            };
            foreach (IRobot robot in robots)
            {
                robot.Work();
            }
        }
    }
}
