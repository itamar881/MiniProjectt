using SQLite;
using SQLiteNetExtensions.Attributes;
using SQLiteNetExtensionsAsync;
using System;
using System.Collections.Generic;
using System.Text;
namespace MiniProjectt.Models
{
    [Table("RewardBank")]
    public class RewardBank
    {
        [ForeignKey(typeof(User))]
        public int user_id { get; set; }
        [PrimaryKey]
        public int bank_Id { get; set; }
        [OneToOne]
        public User users { get; set; }
        public int totalearnedPoints { get; set; }
        public int currentMinuteBalance { get; set; }
        
        public string last_updated{ get; set; }    

    }
}
