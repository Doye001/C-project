using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserAccount
{
    internal class Database
    {
        public void OpenConnection()
        {
            Console.WriteLine();
        }

        public void CloseConnection()
        {
            Console.WriteLine();
        }

        public int AuthenticateUser(string sql)
        {
            return new Random().Next();
        }
    }
}
