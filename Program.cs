namespace UserListe_Validieren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = string.Empty;
            string input2 = string.Empty;
            List<User> users = new List<User>();
            int b = 0;

            Console.WriteLine("**||BenutzerManagment||**\n\n");

            UserManager manager = new UserManager(users);

            while (true)
            {
                Console.Write("\nNeuen Benutzer Hinzufügen:[0]\n"+
                    "Benutzer löschen[1]\n" +
                    "Benutzer ausgeben[2]\n" +
                    "Programm beenden[3]\n");
                b = Convert.ToInt32(Console.ReadLine());

                if (b == 0)
                {
                    Console.Write("Bitte geben Sie ihren Namen ein:");
                    input = Console.ReadLine();
                    Console.Write("Bitte geben Sie ihre E-mail Adresse ein:");
                    input2 = Console.ReadLine();

                    User user = new User(input, input2);
                    try
                    {
                        manager.AddUser(user);
                    }
                    catch (InvalidEmailException x)
                    {
                        Console.WriteLine(x.Message);
                    }
                }
                else if (b == 1)
                {
                    Console.Write("Bitte geben Sie den Namen des Benutzers ein:");
                    input = Console.ReadLine();

                    manager.RemoveUser(input);

                }
                else if(b == 2)
                {
                    Console.WriteLine(manager.ToString());
                }
                else
                {
                    break;
                }
            }
        }
    }
}
