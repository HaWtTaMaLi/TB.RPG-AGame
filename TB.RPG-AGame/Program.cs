using System;
using System.IO;
using System.Web;

namespace TB.RPG_AGame
{
    internal class Program
    {
        static string[] rawMapData;
        static void Main()
        {
            rawMapData = File.ReadAllLines("Map.txt");
            Console.CursorVisible = false;

            Console.WriteLine("Text Based RPG - A Game");

            //not how we want to display the map
            RawMapData();

            Console.WriteLine("");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }

        static void RawMapData()
        {
            Console.WriteLine("\n Display Raw Map Data");
            Console.WriteLine("");
            foreach (string row in rawMapData)
            {
                Console.WriteLine(row);
            }

            //░ = Grass ▓ = Path  ≈ = water
            //¢ = coin  Ü = Enemy ò = Player
            //║ = Walls ─ = Doors Φ = Trees
        }
    }
}
