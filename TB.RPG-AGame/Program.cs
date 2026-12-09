using System;
using System.IO;
using System.Diagnostics;
using System.Threading;

namespace TB.RPG_AGame
{
    internal class Program
    {
        //Map is 30x30
        static string[] rawMapData;
        //give the map the raw map data
        static char[,] map;
        static int mapHeight;
        static int mapWidth;
        //
        static char player = 'è';
        static char enemyU = 'Ü';
        static char coin = '¢';

        static int playerX = 4;
        static int playerY = 9;
        static int playerCurrHealth;
        static int playerMaxHealth = 100;
        static int playerKillCount;

        //make enemies an array to have more then one?
        static int enemyX = 5;
        static int enemyY = 22;
        static Random rand = new Random();
        static int enemyMoveDirection;
        static int enemyCurrHealth;
        static int enemyMaxHealth = 100;

        static int coinX;
        static int coinY;
        static int coinValue;
        static int playerMoney;

        static ConsoleKeyInfo keyInfo;
        static String playerMoveDirection;
        static bool isGameRunning;
        static bool isCollected;

        static int enemyRespawnTimer;

        static void Main()
        {
            //read the map data
            rawMapData = File.ReadAllLines("Map.txt");

            //get the width and height from the raw map data
            mapHeight = rawMapData.Length;
            mapWidth = rawMapData[0].Length;

            //give map the width and height from raw map data
            map = new char[mapWidth, mapHeight];

            //Hide the blinking cursor
            Console.CursorVisible = false;
            
            //Game Setup
            ConvertMapData();

            //Initialize
            playerCurrHealth = playerMaxHealth;
            enemyCurrHealth = enemyMaxHealth;
            playerMoney = 0;
            coinValue = 5;
            isCollected = false;
            enemyRespawnTimer = 0;
            playerKillCount = 0;

            //Start the game
            Console.WriteLine("A Text Based RPG");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Welcome to a Game!");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Please, Maximize the Window!");
            Console.WriteLine("");

            //set at the bottom of the console window
            Console.SetCursorPosition(0, 28);
            Console.WriteLine("Then, Hit any key to continue...");
            Console.ReadKey(true);
            Console.Clear();

            //game loop
            isGameRunning = true;
            while (isGameRunning)
            {
                //Draw
                DrawMap();
                DrawHUD();
                DrawEnemies();
                DrawPlayer();

                //Update
                UpdatePlayerCoins();
                UpdateEnemySpawnTimer();
                //
                UpdateEnemies();
                UpdatePlayer();
                //UI Updates
                UpdateEnemyHealth();
                UpdatePlayerHealth();
            }

            Console.Clear();
            Console.WriteLine("\nGame Over!");
            Console.WriteLine("\nKills: " + playerKillCount+ " | Gold: " + playerMoney);
            Console.WriteLine("");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }
        //bools
        static bool IsEnemy(int x, int y)
        {
            //
            if (x == enemyX && y == enemyY) return true;

            return false;
        }
        static bool IsCoin(int x, int y)
        {
            //
            if (x == coinX && y == coinY) return true;

            return false;
        }
        static bool IsPlayer(int x, int y)
        {
            //
            if(x == playerX && y == playerY) return true;

            return false;
        }
        static bool IsWall(int x, int y)
        {
            //
            char tile = map[x, y];

            if (tile == '≈') return true;
            if (tile == '~') return true;

            if (tile == '║') return true;
            if (tile == '═') return true;
            if (tile == '╝') return true;
            if (tile == '╗') return true;
            if (tile == '╚') return true;
            if (tile == '╔') return true;
            if (tile == '╨') return true;
            if (tile == '╥') return true;
            if (tile == '╡') return true;
            if (tile == '╞') return true;

            if (tile == 'Φ') return true;
            if (tile == '─') return true;
            if (tile == '#') return true;

            return false;
        }

        //Draw
        static void DrawHUD()
        {
            //does not update numbers!

            //Set the font colour and the background colour
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.Black;

            //Player Health
            Console.SetCursorPosition(35, 5);
            Console.WriteLine("Player Health: ");

            //Player Gold
            Console.SetCursorPosition(35, 7);
            Console.WriteLine("Gold: ");

            //Player kill coint
            Console.SetCursorPosition(35, 6);
            Console.WriteLine("Kills:");
            Console.SetCursorPosition(42, 6);
            Console.WriteLine(playerKillCount);

            //Enemy Health
            Console.SetCursorPosition(35, 19);
            Console.WriteLine("Enemy Health: ");

            //Set Key Viewer
            Console.SetCursorPosition(2, 29);
            Console.WriteLine("" + playerMoveDirection);
            Console.SetCursorPosition(1, 30);
            Console.WriteLine("Key");

            Console.SetCursorPosition(10, 29);
            Console.WriteLine("Press W A S D to move");

            //set the values back to defaults
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;
        }

        static void DrawPlayer()
        {
            Console.SetCursorPosition(playerX, playerY);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.BackgroundColor = ConsoleColor.White;

            Console.Write(player);
        }

        static void DrawEnemies()
        {
            //if the enemys health is greater then 0
            if (enemyCurrHealth > 0)
            {
                Console.SetCursorPosition(enemyX, enemyY);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.BackgroundColor = ConsoleColor.Gray;

                Console.Write(enemyU);
            }
            else
            {
                //the enemy is dead
                Console.SetCursorPosition(enemyX, enemyY);
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.Gray;

                Console.Write(enemyU);
            }
        }
        
        //Updates
        static void UpdatePlayerHealth()
        {
            //Set the font colour and the background colour
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.Black;

            //reset the player health
            Console.SetCursorPosition(50, 5);
            Console.Write("   ");

            //update player health numbers
            Console.SetCursorPosition(50, 5);
            Console.Write(playerCurrHealth);

            //set the values back to defaults
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;

            ///////////////////////////////////////////
            
            //if the player is dead
            if (playerCurrHealth <= 0)
            {
                //cap the health
                playerCurrHealth = 0;
                //exit to game over
                isGameRunning = false;
            }

            if (playerCurrHealth > playerMaxHealth)
            {
                playerCurrHealth = playerMaxHealth;
            }
        }

        static void UpdateEnemyHealth()
        {
            //Set the font colour and the background colour
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.Black;

            //reset the enemy health
            Console.SetCursorPosition(50, 19);
            Console.Write("   ");

            //update enemy health numbers
            Console.SetCursorPosition(50, 19);
            Console.WriteLine(enemyCurrHealth);

            //set the values back to defaults
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;

            ////////////////////////////////////////////
            
            //if the enemy is dead
            if (enemyCurrHealth <= 0)
            {
                //cap the health
                enemyCurrHealth = 0;
            }
        }

        static void UpdatePlayerCoins()
        {
            //Set the font colour and the background colour
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.Black;

            //reset the enemy health
            Console.SetCursorPosition(41, 7);
            Console.Write("             ");

            //update enemy health numbers
            Console.SetCursorPosition(41, 7);
            Console.WriteLine(playerMoney);

            //set the values back to defaults
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;

            ////////////////////////////////////////////
            
            //if the enemy is dead and the coin has not been collected
            if (enemyCurrHealth == 0 && isCollected == false)
            {
                //set the coin position to the enemy position
                coinY = enemyY;
                coinX = enemyX;

                //draw the coin
                Console.SetCursorPosition(coinX, coinY);
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.BackgroundColor = ConsoleColor.Black;

                Console.Write(coin);

                isCollected = false;
            }

            //if the coin has been collected
            if (isCollected)
            {
                //reset the coin position
                coinX = 0;
                coinY = 0;
            }
        }

        static void UpdateEnemySpawnTimer()
        {
            //how many turns? till respawn
            int timerCount = 15;

            if (isCollected)
            {
                //count to 15
                enemyRespawnTimer++;

                //if its collected and the timer equals 15
                if (isCollected && enemyRespawnTimer == timerCount)
                {
                    RespawnEnemy();

                    //reset timer
                    enemyRespawnTimer = 0;
                    
                    //reset collected status
                    isCollected = false;
                }
            }
        }

        static void UpdateEnemies()
        {
            //if the enemy is alive
            if (enemyCurrHealth > 0)
            {
                //randomly choose if the enemy will move in the positive or negative direction
                enemyMoveDirection = rand.Next(0, 4);

                //delta values for enemy movement
                int dX = 0;
                int dY = 0;

                //DX
                if (enemyMoveDirection == 0) dX = -1;
                if (enemyMoveDirection == 1) dX = +1;
                //DY
                if (enemyMoveDirection == 2) dY = -1;
                if (enemyMoveDirection == 3) dY = +1;

                //detect player
                if (IsPlayer(enemyX + dX, enemyY + dY))
                {
                    //do damage to player
                    PlayerTakesDamage(10);

                    return;
                }

                ////detect wall
                int nextTileX = enemyX + dX;
                int nextTileY = enemyY + dY;
                if (IsWall(nextTileX, nextTileY)) return;

                //move enemy
                enemyX = enemyX + dX;
                enemyY = enemyY + dY;

                //debugging Enemy values
                Debug.WriteLine("\nEnemy Move Direction: " + enemyMoveDirection);
                Debug.WriteLine("Enemy Delta X,Y : (" + dX +","+ dY+")");
                Debug.WriteLine("Enemy Position X,Y: (" + enemyX + "," + enemyY+")");
            }
            //if not alive do nothing
        }

        static void UpdatePlayer()
        {
            //read user input
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            while(Console.KeyAvailable) keyInfo = Console.ReadKey(true);

            playerMoveDirection = keyInfo.KeyChar.ToString();

            //delta values for player movement
            int dY = 0;
            int dX = 0;

            //
            if (keyInfo.Key == ConsoleKey.S) dY = +1; 
            if (keyInfo.Key == ConsoleKey.W) dY = -1;
            if (keyInfo.Key == ConsoleKey.A) dX = -1;
            if (keyInfo.Key == ConsoleKey.D) dX = +1;

            //if the enemy is alive
            if (enemyCurrHealth > 0)
            {
                //detect enemy
                if (IsEnemy(playerX + dX, playerY + dY))
                {
                    //do damage to enemy
                    DealDamageToEnemy(10);

                    //cant walk on enemy    
                    return;
                }
            }
            //else we walk over the enemy corpse

            //detect coin
            if (IsCoin(playerX + dX, playerY + dY))
            {
                //add money
                AddMoney();
                AddKill();

                IncreaseHealth(50);

                //cant walk on coin
                return;
            }

            //detect wall
            int nextTileX = playerX + dX;
            int nextTileY = playerY + dY;
            if (IsWall(nextTileX, nextTileY)) return;

            //move player
            playerX = playerX + dX;
            playerY = playerY + dY;

           //debugging Player values
            Debug.WriteLine("\nPlayer Delta X,Y : (" + dX + "," + dY + ")");
            Debug.WriteLine("Player Position X,Y: (" + playerX + "," + playerY + ")");
        }
        
        //
        static void PlayerTakesDamage(int dmg)
        {
            //
            playerCurrHealth -= dmg;
        }

        static void DealDamageToEnemy(int dmg)
        {
            //Debug before
            Debug.WriteLine("\nEnemy health - damage = ");
            Debug.Write(enemyCurrHealth + " - " + dmg);

            //enemy health - damage 
            enemyCurrHealth -= dmg;

            //Debug after
            Debug.WriteLine(" = " + enemyCurrHealth);
        }

        static void IncreaseHealth(int hp)
        {
            playerCurrHealth += hp;
        }

        static void RespawnEnemy()
        {
            //ill fix this later with current positions and spawn positions
            enemyX = 5;
            enemyY = 22;

            enemyCurrHealth = enemyMaxHealth;
        }

        static void AddMoney()
        {
            //set the coin to collected
            isCollected = true;

            playerMoney += coinValue;
        }

        static void AddKill()
        {
            //
            playerKillCount++;
        }

        //Map
        static void DrawRawMap()
        {
            Console.WriteLine("\n Display Raw Map Data");
            Console.WriteLine("");
            foreach (string row in rawMapData)
            {
                Console.WriteLine(row);
            }
        }

        static void ConvertMapData()
        {
            for (int row = 0; row < mapHeight; row++)
            {
                string currentRow = rawMapData[row];

                for(int col = 0; col < mapWidth; col++)
                {
                    char currentTile = currentRow[col];
                    map[col, row] = currentTile;
                }
            }
        }

        static void DrawMap()
        {
            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    SetTileColour(map[x,y]);
                    Console.SetCursorPosition(x, y);
                    Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
            //Set the console colors back to default after printing the map
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;
        }

        static void SetTileColour(Char tile)
        {
            switch (tile)
            {
                //Grass
                case '░':
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                //Grass Shadow
                case '▒':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                //Flowers
                case '·':
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                //Indoor Floor
                case ' ':
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    break;
                //Indoor Shadow Floor
                case '█':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                //Paths
                case '▓':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                //Water
                case '≈':
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                case '~':
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                //house
                case '║':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '═':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╝':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╗':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╚':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╔':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╨':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╥':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╡':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╞':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                //Trees
                case 'Φ':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                //doors
                case '─':
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                case '#':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
            }
        }
    }
}