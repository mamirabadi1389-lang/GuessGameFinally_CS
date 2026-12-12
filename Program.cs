using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
namespace GuessGame_Project
{

    internal class Program
    {
        static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("1.Show_Number");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("2.Start");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("3.exit");
        }
        static void ShowHint(string userInput, string answer)
        {
            for (int j = 0; j < 4; j++)
            {
                int difference = Math.Abs(userInput[j] - answer[j]);

                if (difference == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (difference == 1)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else if (difference == 2)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }

                Console.Write(userInput[j]);
            }

            Console.ResetColor();
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            
            string Art = "\u001b[0;37m \u001b[0m\r\n\u001b[0;37m \u001b[0m\r\n\u001b[0;31m  \u001b[0;31;41m▀\u001b[0;33;41m▄▄▄▄▄▄▄\u001b[0;31;41m▀\u001b[0;37m     \u001b[0;31;41m▀\u001b[0;33;41m▄▄\u001b[0;33m▄\u001b[0;37m \u001b[0;33m▄\u001b[0;33;41m▄▄\u001b[0;31;41m▀\u001b[0;37m     \u001b[0;33m▄\u001b[0;33;43m▀▀\u001b[0;37;41m█▀▀█\u001b[0;33;43m▀\u001b[0;33;41m▄\u001b[0;33m▄\u001b[0;37m     \u001b[0;33m▄\u001b[0;33;43m▀▀\u001b[0;37;41m█▀▀█\u001b[0;33;43m▀\u001b[0;33;41m▄\u001b[0;33m▄\u001b[0;37m     \u001b[0;33m▄\u001b[0;33;43m▀▀\u001b[0;37;41m█▀▀█\u001b[0;33;43m▀\u001b[0;33;41m▄\u001b[0;33m▄\u001b[0;37m  \u001b[0m\r\n\u001b[0;31m \u001b[0;33m█\u001b[0;33;41m█▓█\u001b[0;31m█▀█\u001b[0;33;41m█▓█\u001b[0;33m█\u001b[0;37m   \u001b[0;33m█\u001b[0;33;41m█▓█\u001b[0;31m█\u001b[0;37m \u001b[0;33m█\u001b[0;33;41m█▓█\u001b[0;31m█\u001b[0;37m   \u001b[0;33m█\u001b[0;33;43m ░\u001b[0;37;41m▒\u001b[0;33m█\u001b[0;37m  \u001b[0;33;41m▒█▓█\u001b[0;31;41m░\u001b[0;37m   \u001b[0;33m█\u001b[0;33;43m ░\u001b[0;37;41m▒\u001b[0;33m█\u001b[0;37m  \u001b[0;33;41m▒█▓█\u001b[0;31;41m░\u001b[0;37m   \u001b[0;33m█\u001b[0;33;43m ░\u001b[0;37;41m▒\u001b[0;33m█\u001b[0;37m  \u001b[0;33;41m▒█▓█\u001b[0;31;41m░\u001b[0;37m \u001b[0m\r\n\u001b[0;31m█\u001b[0;33;41m▓▒▓ \u001b[0;37m   \u001b[0;33;41m ▓▒▓\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;41m▓▒▓ \u001b[0;37m   \u001b[0;33;41m ▓▒▓\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;43m▒░▒\u001b[0;37;41m░\u001b[0;37m   \u001b[0;33;41m░▓▀▀\u001b[0;31m▀\u001b[0;37m  \u001b[0;31m█\u001b[0;33;43m▒░▒\u001b[0;37;41m░░\u001b[0;37m  \u001b[0;31m▀\u001b[0;33;41m░▀▀\u001b[0;31m▀\u001b[0;37m  \u001b[0;31m█\u001b[0;33;43m▒░▒\u001b[0;37;41m░░\u001b[0;37m  \u001b[0;31m▀\u001b[0;33;41m░▀▀\u001b[0;31m▀\u001b[0;37m \u001b[0m\r\n\u001b[0;31m█\u001b[0;33;41m▒░▒\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m▒░▒\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;41m▒░▒\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m▒░▒\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;43m▒▓▒\u001b[0;31m█▀■▀▀▀\u001b[0;37m       \u001b[0;31m▀\u001b[0;90m▀▀▀▀▄▄▄▄\u001b[0;33m▄\u001b[0;37m     \u001b[0;31m▀\u001b[0;90m▀▀▀▀▄▄▄▄\u001b[0;33m▄\u001b[0;37m  \u001b[0m\r\n\u001b[0;31m█\u001b[0;33;41m░ ░\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m░ ░\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;41m░ ░\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m░ ░\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;43m▓█▓\u001b[0;31;41m░\u001b[0;37m    \u001b[0;33m▄▄■▄\u001b[0;37m   \u001b[0;33m▄▄\u001b[0;90m▄\u001b[0;31m▄▄\u001b[0;37m  \u001b[0;31m▐\u001b[0;31;41m░\u001b[0;33;43m▓█▓\u001b[0;31m█\u001b[0;37m  \u001b[0;33m▄▄\u001b[0;90m▄\u001b[0;31m▄▄\u001b[0;37m  \u001b[0;31m▐\u001b[0;31;41m░\u001b[0;33;43m▓█▓\u001b[0;31m█\u001b[0m\r\n\u001b[0;37m \u001b[0;31m█\u001b[0;31;41m \u001b[0;33;41m░▒ \u001b[0;31m▄\u001b[0;33;41m ▒░\u001b[0;31;41m \u001b[0;31m██\u001b[0;37m  \u001b[0;31m█\u001b[0;31;41m \u001b[0;33;41m░▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;33;41m▒░\u001b[0;31;41m \u001b[0;31m█\u001b[0;37m   \u001b[0;31m█\u001b[0;31;41m \u001b[0;33;41m░\u001b[0;31;41m▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;33;41m▒░░▒\u001b[0;31;41m▓\u001b[0;31m▌\u001b[0;37m \u001b[0;31m▐\u001b[0;31;41m▓\u001b[0;33;41m▒░░▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;31;41m▒\u001b[0;33;41m░\u001b[0;31;41m \u001b[0;31m█▀\u001b[0;37m \u001b[0;31m▐\u001b[0;31;41m▓\u001b[0;33;41m▒░░▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;31;41m▒\u001b[0;33;41m░\u001b[0;31;41m \u001b[0;31m█▀\u001b[0m\r\n\u001b[0;37m  \u001b[0;31m▀\u001b[0;31;41m▄▄▄\u001b[0;31m■\u001b[0;31;41m▄■\u001b[0;33;41m░\u001b[0;31m█\u001b[0;33;41m░\u001b[0;31m█\u001b[0;37m   \u001b[0;31m▀\u001b[0;31;41m▄▄▄▄▄▄▄\u001b[0;31m▀\u001b[0;37m      \u001b[0;31m▀\u001b[0;31;41m▄▄▄▄\u001b[0;31m▀▀▀▀\u001b[0;37m     \u001b[0;31m▀▀▀▀\u001b[0;31;41m▄▄▄▄\u001b[0;31m▀\u001b[0;37m      \u001b[0;31m▀▀▀▀\u001b[0;31;41m▄▄▄▄\u001b[0;31m▀\u001b[0;37m   \u001b[0m\r\n\u001b[0;37m    \u001b[0;33m▄▄\u001b[0;37m  \u001b[0;31m█\u001b[0;33;41m▒\u001b[0;31m█\u001b[0;33;41m▒\u001b[0;31m█\u001b[0;37m                                                           \u001b[0m\r\n\u001b[0;37m  \u001b[0;33m▄\u001b[0;33;41m▄▀▀▄▄▄▓▄▀\u001b[0;31m█\u001b[0;37m                                                           \u001b[0m\r\n\u001b[0;37m   \u001b[0;31m▀\u001b[0;37m  \u001b[0;33m▀▀▀▀▀▀\u001b[0;37m                                                            \u001b[0m";
            Ansi.Animate(Art, seconds:4);
            //Ansi.StartBanner(Art);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("____________________________________________________________________________");
            Random random = new Random();
            string Adad_asli = random.Next(1000, 9999).ToString();
            while (true)
            {
                ShowMenu();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("x_x enter your guess x_x -> ");
                string Choice = Console.ReadLine();
                if (Choice == "1")
                {
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.WriteLine("______________________");
                    Console.Write(" |=[]=--=[]=--=[]=Finaly Number --> ");
                    Console.WriteLine(Adad_asli);
                    Console.WriteLine("______________________");
                }
                if (Choice == "3")
                {
                    Console.WriteLine("exit ...");
                    break;
                }
                if (Choice == "2")
                {
                    int i = 10;
                    while (i > 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Enter");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(" Your");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write(" Guess -> ");
                        try
                        {
                            string UserInput = Console.ReadLine().PadLeft(4, '0');
                            if (UserInput == Adad_asli)
                            {
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.WriteLine("ok good");
                                break;
                            }
                            else
                            {
                                i--;
                                Console.WriteLine($"Eshtebah Vared kardid {i} talash digar");
                                ShowHint(UserInput, Adad_asli);
                                if (i == 0)
                                {
                                    Console.WriteLine(@"tamom shod dadash gand zadi  ( ﾉ ﾟｰﾟ)ﾉ( ﾉ ﾟｰﾟ)ﾉ ");
                                    break;
                                }
                            }

                        }
                        catch (Exception)
                        {

                            Console.WriteLine("adad vared konid ");
                        }
                    }
                }
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
            //Ansi.StopBanner();
        }
    }
}
