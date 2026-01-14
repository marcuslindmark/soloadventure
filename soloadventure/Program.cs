using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soloadventure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar mina rumsobjekt
            Room rum1 = new Room();
            {
                rum1.description = "Du vaknar upp i en kall fängelsecell.\n" +
                                   "Det finns en dörr och ett litet fönster.\n" +
                                   "Vad vill du göra?\n" +
                                   "1) Öppna dörren\n" +
                                   "2) Öppna fönstret\n" +
                                   "3) Leta i rummet";
         
            }

                        
            
            // Skapar ett nytt spelarobjekt
            Player torvald = new Player();
            { 
                torvald.name = "Torvald";
                torvald.health = 20;
            }


            Player spelfigur2 = new Player();
            { 
                spelfigur2.name = "Kerstin";
                spelfigur2.health = 15;
            }

            torvald.ShowStatus();

            spelfigur2.ShowStatus();

            Console.WriteLine("Oj då! Torvald tog skada!");

            torvald.TakeDamage(2);

            torvald.ShowStatus();

            bool harNyckel = false;

            rum1.Enter();

            while (true)
            {
                string val = Console.ReadLine();

                if (val == "1")
                {
                    if (harNyckel == false)
                    {
                        Console.WriteLine("Dörren är låst. Du behöver en nyckel.");
                    }
                    else if (harNyckel == true)
                    {
                        Console.WriteLine("Dörren öppnas du är fri!");
                        break;
                    }
                }
                else if (val == "2")
                {
                    Console.WriteLine("Fönstret sitter fast. Du kan inte öppna det.");
                }
                else if (val == "3")
                {
                    Console.WriteLine("Du letar runt och hittar en nyckel under sängen!");
                    harNyckel = true;
                }
                else
                {
                    Console.WriteLine("Jag förstår inte vad du menar.");
                }
            }


        }

        
    }
   
    class Player 
    {
        public string name;
        public int health;

        public void ShowStatus()
        {
            Console.WriteLine($"{name} har {health} kvar.");
        }

        public int TakeDamage(int amount)
        {
            health = health - amount;
            return health;
        }

        public void Attack(Enemy)
    }

    class Room
    {
        public string description;

        public void Enter()
        {
            Console.WriteLine(description);
        }
    
    }
}

   
