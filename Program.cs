using System.Text;
using System.Security.Cryptography;

namespace UserAccount
{
    internal class Program
    {
        private static string hashPassword(string password)
        {
            byte[] tmpPassword = ASCIIEncoding.ASCII.GetBytes(password);
            byte[] tmpHash = new MD5CryptoServiceProvider().ComputeHash(tmpPassword);
            string hash = System.Text.Encoding.UTF8.GetString(tmpHash, 0, tmpHash.Length);

            return hash;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter username:");
            string email = Console.ReadLine();
            Console.WriteLine("Enter password:");
            string password = Console.ReadLine();
            password = hashPassword(password);

            Database database = new Database();
            database.OpenConnection();

            string sql = $"SELECT Id FROM WebsiteUsers WHERE Username = '{email}' AND Password = '{password}'";

            int UserId = database.AuthenticateUser(sql);

            if (UserId != -1)
            {
                WebsiteAccount websiteAccount = new WebsiteAccount(UserId, email, password);
            }
            else
            {
                Console.WriteLine("Invalid details");
            }

            database.CloseConnection();
        }
    }
}
