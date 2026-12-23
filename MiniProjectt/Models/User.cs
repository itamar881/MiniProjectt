using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using SQLite;
using SQLiteNetExtensions.Attributes;

namespace MiniProjectt.Models
{
    [Table("Users")]
    public class User
    {
        
        [PrimaryKey]
       public int userid { get; set; }
        [ForeignKey(typeof(RewardBank))]
        public int bank_Id { get; set; }
        [OneToOne]
        public RewardBank Rewards { get; set; }
        public string Username { get; set; }
        [Unique]
        public string Email { get; set; }   


        public string Password { get; set; }
         public string firstname { get; set; }
        public string lastname { get; set; }
      
        public string grade_level { get; set; }
     

    }
}
