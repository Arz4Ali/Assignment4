namespace task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
              Player p = new Player();


                p.playerName = "Hero";
                p.level = 1;
                p.health = 100;

                Player P2 = new Player("DrakLord",10,50000);
                
                //player p
                Console.WriteLine($"Player Name: {p.playerName}, Level: {p.level}, Health: {p.health}");

                //player p2
                Console.WriteLine($"Player Name: {P2.playerName}, Level: {P2.level}, Health: {P2.health}");

            }
        }
    }
