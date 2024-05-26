namespace UserListe_Validieren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User x = new User("Samuel", "tafernersamuel@gmail.com");
            x.IsValidEmail();
        }
    }
}
