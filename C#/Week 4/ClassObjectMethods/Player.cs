namespace ClassObjectMethods
{
    public class Player
    {
        // Fields (suru ko safe value sahit)
        public string PlayerName = "Unknown";
        public int Level = 1;
        public int Health = 100;

        // Default constructor: message matra print garcha
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // Parameterized constructor: tinai field set garcha
        public Player(string playerName, int level, int health)
        {
            PlayerName = playerName;
            Level = level;
            Health = health;
        }
    }
}