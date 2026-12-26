using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        //Ask the user to enter their name
        Console.WriteLine("Enter your name: ");
        String playerName = Console.ReadLine(); //Console.ReadLine() pauses program and waits for input
        
        //create Player object
        Player player = new Player(playerName);

        //Test player stats
        Console.WriteLine(player.GetStats());

        //Display a welcome message
        Console.WriteLine($@"Welcome, {playerName}");

        //Continue with menu loop
        bool playing = true;
        while (playing)
        {
            //Display the main menu options
            Console.WriteLine($@"
            Menu
            1. View player stats
            2. Fight a creature
            3. Exit
            ");

        //Read the user's menu choice as a string
        //We will decide what to do with it using a switch statement
        string choice = Console.ReadLine();

        try
        {
            //The switch checks the value of choice
            //Each case represents one menu option
            switch (choice)
                {
                    case "1":
                        Console.WriteLine(player.GetStats());
                        break;

                    case "2":
                        //create a list of creatures
                        List<Creature> creatures = new List<Creature>() { new Goblin(), new Troll(), new Dragon() };

                        //Pick random creature to fight
                        Random rand = new Random();
                        Creature enemy = creatures[rand.Next(creatures.Count)];

                        Console.WriteLine($"\nA wild {enemy.Name} appears!\n");
                        
                        //Combat loop
                        while (player.IsAlive() && enemy.IsAlive())
                        {
                            //Player chooses attack type
                            Console.WriteLine("\nChoose your attack:");
                            Console.WriteLine("1. Normal attack");
                            Console.WriteLine("2. Special attack");

                            string attackChoice = Console.ReadLine();

                            if (attackChoice == "1")
                            {
                                player.Attack(enemy);
                            }
                            else if (attackChoice == "2")
                            {
                                player.Attack(enemy, 2);
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice! You lose your turn");
                            }

                            if (!enemy.IsAlive())       //check if enemy died
                            {
                                Console.WriteLine($@"{enemy.Name} has been defeated!\n");
                            break;
                            }

                            enemy.Attack(player);        //Enemy attacks
                            if (!player.IsAlive())
                            {
                                Console.WriteLine($"{player.Name} has been defeated! Game Over. \n");
                                playing = false;
                                break;
                            }

                            //Pause between rounds
                            Console.WriteLine("\nPress Enter to continue to next round...");
                            Console.ReadLine();
                        }
                        break;

                    case "3":
                        //Setting playing to false causes the while loop to stop
                        //This exits the program cleanly
                        playing = false;
                        Console.WriteLine($@"Goodbye");
                        break;

                    default:
                        //This runs if the user enters anything other than 1, 2 or 3
                        Console.WriteLine($@"Invalid choice");
                        break;
                }
            }
            catch
            {
                //If something unexpected goes wrong, the program will not crash
                //Instead, this message is shown and the menu continues
                Console.WriteLine($@"Something went wrong ");
            }
        }
    }
}

// ========================
// PLAYER CLASS PLACEHOLDER
// ========================

class Player
{
    //Player fields
    private int health;
    private int attackPower;
    public string Name { get; private set;}

    //Constructor
    public Player(string name)
    {
        Name = name;
        health = 100;
        attackPower = 10;
    }

    //Method to get player stats
    public string GetStats()
    {
        return $"Player: {Name}\nHealth: {health}\nAttack Power: {attackPower}";
    }

    // Method reduce health when taking damage
    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health < 0) health = 0;
        Console.WriteLine($"{Name} took {amount} damage! Health is now {health}");
    }

    //Method to attack creature
    public void Attack(Creature target)
    {
        Console.WriteLine($"{Name} attacks {target.Name} for {attackPower} damage!");
        target.TakeDamage(attackPower);
    }

    //overloaded method: attack with a multiplier (special attack)
    public void Attack(Creature target, int multiplier)
    {
        int damage = attackPower * multiplier;
        Console.WriteLine($"{Name} performs a special attack on {target.Name} for {damage} damage!");
        target.TakeDamage(damage);
    }

    //Check if player is alive
    public bool IsAlive()
    {
        return health > 0;
    }
}

// ===================
// CREATURE BASE CLASS
// ===================

abstract class Creature

{
    public string Name { get; protected set; } //every creature has a name
    protected int health;
    protected int attackPower;

    public Creature(string name, int health, int attackPower)
    {
        Name = name;
        this.health = health;
        this.attackPower = attackPower;
    }

    //reducing healh
    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health < 0) health = 0;
        Console.WriteLine($"{Name} took {amount} damage! Health is now {health}");
    }

    //abstract method - every creature must implement their own attack
    public abstract void Attack(Player player);

    //check if creature is alive
    public bool IsAlive()
    {
        return health > 0;
    }
}

// ==================
// GOBLIN CLASS
// ==================

class Goblin : Creature
{
    public Goblin() : base("Goblin", 35, 5) { } //Name, Health, attackPower

    public override void Attack(Player player)
    {
        Console.WriteLine($"{Name} swings a club at {player.Name} for {attackPower} damage!");
        player.TakeDamage(attackPower);
    }
}

// ==================
// TROLL CLASS
// ==================

class Troll : Creature
{
    public Troll() : base("Troll", 50, 8) { } //Name, Health, AttackPower

    public override void Attack(Player player)
    {
        Console.WriteLine($"{Name} swings a heavy club at {player.Name} for {attackPower} damage!");
        player.TakeDamage(attackPower);
    }
}

class Dragon : Creature
{
    public Dragon() : base("Dragon", 100, 15) { } //Name, Health, AttackPower

    public override void Attack(Player player)
    {
        Console.WriteLine($"{Name} breathes fire at {player.Name} for {attackPower} damage!");
        player.TakeDamage(attackPower);
    }
}
