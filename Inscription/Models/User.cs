namespace Inscription.Models
{
    public class User
    {
        public string email { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public string password { get; set; }
        public int tantativ { get; set; } = 0;
        public bool IsBlocked { get; set; } = false;
    }
}
