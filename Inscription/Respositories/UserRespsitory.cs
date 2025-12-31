using Inscription.Models;
using Microsoft.Data.SqlClient;
namespace Inscription.Respositories
{
    public class UserRespsitory: IUserRespsitorycs
    {
        IConfiguration configuration;
        public UserRespsitory(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public void Add(User u)
        {
            SqlConnection cn = new SqlConnection(configuration.GetConnectionString("default"));

            cn.Open();
            SqlCommand SqlCommand = new SqlCommand("insert into [User] values('" + u.email + "', '" + u.nom + "', '" + u.prenom + "', '" + u.password  + ")", cn);
            SqlCommand.ExecuteNonQuery();


            cn.Close();

        }
    }
}
