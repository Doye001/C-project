using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserAccount
{
    internal class WebsiteAccount
    {
       public int Id { get; set; }

       public string Email { get; set; }

       public string Password { get; set; }

        public WebsiteAccount(int Id, string Email, string Password)
        {
            this.Id = Id;
        }



    }
}
