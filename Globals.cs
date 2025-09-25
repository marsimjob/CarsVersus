using CarShowRace.ConsoleRacingGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShowRace
{
    internal class Globals
    {
        // Let a player choose a car via arrow keys + Enter.
        // Returns the index in the car list.
        public static int ChooseCar(List<Car> cars, ConsoleColor arrowColor, string prompt)
        {
            int index = 0;
            ConsoleKey key;

            // Testing do....while loop
            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(prompt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("(Use arrow keys to move, ENTER to select, S to show details)");
                Console.ResetColor();
                Console.WriteLine();

                for (int i = 0; i < cars.Count; i++)
                {
                    if (i == index)
                    {
                        Console.ForegroundColor = arrowColor;
                        Console.Write("► ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write("   ");
                    }
                    Console.WriteLine($"{cars[i].Name}");
                }

                var keyInfo = Console.ReadKey(true);
                key = keyInfo.Key;

                if (key == ConsoleKey.RightArrow || key == ConsoleKey.DownArrow)
                {
                    index = (index + 1) % cars.Count;
                    BeepManager.BeepScroll();
                }
                else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.UpArrow)
                {
                    index = (index - 1 + cars.Count) % cars.Count;
                    BeepManager.BeepScroll();

                }
                else if (key == ConsoleKey.S)
                {
                    // Show the detailed ASCII + stats box for the currently selected car
                    cars[index].ShowCar();
                    BeepManager.BeepSelect();
                }
                // If enter key is selected, returns
            } 
            while (key != ConsoleKey.Enter);

            BeepManager.BeepSelect();
            return index;
        }

        // Runs the race by moving each car along a track and animating their positions.
        public static void Race(Car c1, Car c2)
        {
            const int finish = 109;
            int pos1 = 0, pos2 = 0;

            while (pos1 < finish && pos2 < finish)
            {
                BeepManager.StartEngineHum();

                Console.Clear();

                pos1 += c1.MoveCar();
                pos2 += c2.MoveCar();

                pos1 = Math.Min(pos1, finish);
                pos2 = Math.Min(pos2, finish);

                DrawTrackLine(pos1, c1, ConsoleColor.Red);
                DrawTrackLine(pos2, c2, ConsoleColor.Blue);

                // Speed of the update
                Thread.Sleep(200);
                BeepManager.StopEngineHum();
            }

            Console.WriteLine();
            if (pos1 > pos2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{c1.Name} wins!");
            }
            else if (pos2 > pos1)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"{c2.Name} wins!");
            }
            else
            {
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("It's a tie!");
            }
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
        }

        // Draws a single track line for each car horizontal positions
        public static void DrawTrackLine(int position, Car car, ConsoleColor color)
        {
            // Draw the road
            Console.BackgroundColor = ConsoleColor.DarkGray;
            Console.ForegroundColor = ConsoleColor.White;
            string dots = new string('-', position);
            Console.Write(dots);
            Console.ResetColor();
            Console.ForegroundColor = color;
            string carAsciiArt = @"
.-'--`-._
'-O---O--'";
            Console.Write(car.Name);
            Console.WriteLine(carAsciiArt);
            Console.ResetColor();

            Console.WriteLine();
        }

        // Clears and shows a message centered in the consoeel screen
       public static void ShowCenteredMessage(string message)
        {
            int w = Console.WindowWidth;
            int h = Console.WindowHeight;

            int msgWidth = message.Length;
            int msgHeight = 1;

            int top = (h / 2) - (msgHeight / 2);
            if (top < 0) top = 0;

            int left = (w / 2) - (msgWidth / 2);
            if (left < 0) left = 0;

            Console.Clear();
            Console.SetCursorPosition(left, top);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ResetColor();

            BeepManager.PlayHappyBirthday();

            Console.SetCursorPosition(left, top + 2);
            Console.WriteLine("Press ENTER to exit...");
            Console.SetCursorPosition(left, top + 3);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("  MARIO SIMIC 2025");
            Console.ResetColor();
            Console.ReadLine();
        }
        public static void ShowTitleScreen()
        {
            Console.CursorVisible = false;

            string logo = @"
   _________    ____  _____    _    ____________  _____ __  _______
  / ____/   |  / __ \/ ___/   | |  / / ____/ __ \/ ___// / / / ___/
 / /   / /| | / /_/ /\__ \    | | / / __/ / /_/ /\__ \/ / / /\__ \ 
/ /___/ ___ |/ _, _/___/ /    | |/ / /___/ _, _/___/ / /_/ /___/ / 
\____/_/  |_/_/ |_|/____/     |___/_____/_/ |_|/____/\____//____/  
                                                                    
        
                    _____       _____
             .........   {     }     {     }
           (>>\zzzzzz [======================]
           ( <<<\lllll_\\ _        _____    \\
         _,`-,\<   __#:\\::_    __#:::_:__  \\
         /    . `--,#::::\\:::___#::::/__+_\ _\\
        /  _  .`-    `--,/_~~~~~~~~~~~~~~~~~~~~  -,_
        :,// \ .         .  '--,____________   ______`-,
        :: o |.         .  ___ \_____||____\+/     ||~ \
        :;   ;-,_       . ,' _`,======================= \
         \ \_/ _ :`-,_   . ; / \\ ====================== /
          \__/~ /     `-,.; ; o |\___[~~~]_ASCII__[~~~]__:
            ~~~          ; :   ;~ ;  ~~~         ;~~~::;
                          \ \_/ ~/               ::::::;
                           \_/~~/                 \:::/ 
                             ~~~                   ~~~'


";


            // Define the rainbow colors
            ConsoleColor[] rainbowColors = new ConsoleColor[]
            {
        ConsoleColor.Red,
        ConsoleColor.DarkYellow,
        ConsoleColor.Yellow,
        ConsoleColor.Green,
        ConsoleColor.Cyan,
        ConsoleColor.Blue,
        ConsoleColor.Magenta
            };

            int colorIndex = 0;
            int windowWidth = Console.WindowWidth;
            int logoWidth = logo.Split('\n').Max(line => line.Length);
            int left = (windowWidth - logoWidth) / 2;

            while (true)
            {
                // Check for Enter key
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        BeepManager.BeepSelect();
                        break;
                    }
                }

                Console.Clear();

                // Set the current rainbow color
                Console.ForegroundColor = rainbowColors[colorIndex];

                // Print the logo
                foreach (string line in logo.Split('\n'))
                {
                    Console.SetCursorPosition(left, Console.CursorTop);
                    Console.WriteLine(line);
                }

                // Show “Press ENTER to start”
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.SetCursorPosition(Math.Max((windowWidth - 20) / 2, 0), Console.CursorTop);
                Console.Write("Press ENTER to start...");

                // Advance to the next color
                colorIndex = (colorIndex + 1) % rainbowColors.Length;

                // Delay to create the effect
                Thread.Sleep(200);
            }
            Console.ResetColor();
            Console.Clear();
        }
    }
}
