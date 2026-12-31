namespace CurrencyConverterApp.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public bool Validate(string user, string pass)
        {
            return Username == user && Password == pass;
        }
    }
}