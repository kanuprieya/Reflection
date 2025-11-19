using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reflection.Models.Entities
{
        public class User
        {
            [Key]
            [StringLength(100)]
            public string Username { get; set; } // PK

            [Required]
            [StringLength(50)]
            public string FirstName { get; set; }
            [StringLength(50)]
            public string LastName { get; set; }

            [Required]
            [EmailAddress]
            public string MailId { get; set; }

            [Required]
                public string PasswordHash { get; set; } //BCrypt
       public ICollection<Favorite> Favorites { get; set; }//Navgation Property for Favorites in users.

        }

}
