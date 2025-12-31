using Inscription.ViewModels.user;
using Inscription.Models;

namespace Inscription.Mappers
{
    public class UserMapper
    {
        public static User ToModel(RegisterVM vm)
        {
            User user = new User();
            user.email = vm.email;
            user.nom = vm.nom;
            user.prenom = vm.prenom;
            user.password = vm.password;
            return user;

        }
    }
}
