namespace CarShowRace
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading;

    namespace ConsoleRacingGame
    {
        class Program
        {

            static void Main(string[] args)
            {
                Globals.ShowTitleScreen();
                // Setup cars
                List<Car> carList = new List<Car>()
            {
                new Car("Ford", "GT", 300, 1200, 1.1),
                new Car("Chevy", "Camaro", 280, 1300, 1.0),
                new Car("Porsche", "911", 320, 1100, 1.2),
                new Car("BMW", "M3", 290, 1250, 1.05),
                new Car("Audi", "R8", 330, 1150, 1.15),
            };

                // Player 1 picks
                int p1Index = Globals.ChooseCar(carList, ConsoleColor.Red, "Player 1: Choose your car");
                Car player1Car = carList[p1Index];

                // Player 2 picks
                int p2Index = Globals.ChooseCar(carList, ConsoleColor.Blue, "Player 2: Choose your car");
                Car player2Car = carList[p2Index];

                // Race them
                Globals.Race(player1Car, player2Car);

                // Final screen
                Globals.ShowCenteredMessage("Thank you for playing!");
                Environment.Exit(0);
            }

        }
    }
}
