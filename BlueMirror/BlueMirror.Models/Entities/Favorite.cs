using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflection.Models.Entities
{
        public class Favorite
        {
            
            [StringLength(100)]
            public string TrackId { get; set; }
            [StringLength(100)]
            public string Username { get; set; } // PK


            [Required]
            [StringLength(200)]
              public string TrackName { get; set; }

            public DateTime DateAdded { get; set; } = DateTime.Now;

             public User User { get; set; }
        }

    
}
