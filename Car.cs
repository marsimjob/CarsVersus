namespace CarShowRace
{
    using System;

    namespace ConsoleRacingGame
    {
        public class Car
        {
            public string Manufacturer { get; }
            public string Model { get; }
            public int MaxSpeed { get; }
            public int Weight { get; }
            public double AccelerationModifier { get; }

            public Car(string manufacturer, string model, int maxSpeed, int weight, double accelMod = 1.0)
            {
                Manufacturer = manufacturer;
                Model = model;
                MaxSpeed = maxSpeed;
                Weight = weight;
                AccelerationModifier = accelMod;
            }

            public string Name => $"{Manufacturer} {Model}";

            public void ReadInfo()
            {
                Console.Clear();
                Console.WriteLine($"Inspecting: {Name}");
                Console.WriteLine();

                Console.WriteLine($"Manufacturer: {Manufacturer}");
                Console.WriteLine($"Model: {Model}");
                Console.WriteLine($"Max Speed: {MaxSpeed}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Acceleration Modifier: {AccelerationModifier:F2}");

                Console.WriteLine();
                Console.WriteLine("Press ENTER to return...");
                Console.ReadLine();
            }

            public void ShowCar()
            {
                Console.Clear();
                // ASCII art lines
                string[] artLines = new string[]
                {
        "                    ___..................____",
        "           _..--''~_______   _____...----~~~\\\\",
        "       __.'    .-'~       \\\\~      [_`.7     \\\\",
        " .---~~      .'            \\\\           __..--\\\\_",
        "/             `-._          \\\\   _...~~~_..---~  ~~~~~~~~~~~~--.._",
        "\\              /  ~~~~~~----_\\`-~_-~~__          ~~~~~~~---.._    ~--.__",
        " \\     _       |==            |   ~--___--------...__          `-   _.--\"\"\"|",
        "  \\ __/.-._\\   |              |            ~~~~--.  `-._ ___...--~~~_.'|_Y |",
        "   `--'|/~_\\\\  |              |     _____           _.~~~__..--~~_.-~~~.-~/",
        "     | ||| |\\\\_|__            |.../.----.._.        | Y |__...--~~_.-~  _/",
        "      ~\\\\\\ || ~|..__---____   |||||  .'~-. \\\\       |_..-----~~~~   _.~~",
        "        \\`-'/ /     ~~~----...|'''|  |/\"_\"\\ \\\\   |~~'           __.~",
        "         `~~~'                 ~~-:  ||| ~| |\\\\  |        __..~~",
        "                                   ~~|||  | | \\\\/  _.---~~",
        "                                     \\\\  //  | ~~~",
        "                                      \\`-'/  /",
        "                                       `~~~~'  (art by David Palmer)"
                };

                // Choose a color depending on the manufacturer or name
                ConsoleColor artColor = Console.ForegroundColor;  // default

                string lower = Manufacturer.ToLowerInvariant();
                if (lower.Contains("ford"))
                    artColor = ConsoleColor.Magenta;
                else if (lower.Contains("chevy") || lower.Contains("chevrolet"))
                    artColor = ConsoleColor.Yellow;
                else if (lower.Contains("porche") || lower.Contains("porsche"))
                    artColor = ConsoleColor.Red;
                else if (lower.Contains("bmw"))
                    artColor = ConsoleColor.Blue;
                else if (lower.Contains("audi"))
                    artColor = ConsoleColor.White;

                // Print ASCII art in that color
                Console.ForegroundColor = artColor;
                foreach (var line in artLines)
                {
                    Console.WriteLine(line);
                }
                Console.ResetColor();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                // Print stats
                Console.WriteLine("------ Car Stats ------");
                Console.WriteLine($"Name: {Name}");
                Console.WriteLine($"Max Speed: {MaxSpeed}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Acceleration Modifier: {AccelerationModifier:F2}");
                Console.WriteLine("-----------------------");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("Press ENTER to return...");
                Console.ReadLine();
            }

            // Adjust car move speed depending on weight and speed (and acceleration for variation)
            public int MoveCar()
            {
                double value = MaxSpeed * AccelerationModifier / Weight;
                int result = (int)Math.Max(1, Math.Round(value * 50));
                return result;
            }
         
        }

    }
}
