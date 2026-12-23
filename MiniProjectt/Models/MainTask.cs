using SQLite;
using SQLiteNetExtensions.Attributes;
using SQLiteNetExtensionsAsync;
using System;
using System.Collections.Generic;
using System.Text;
namespace MiniProjectt.Models
{
    public enum TaskStatus
    {
         Pending,
        InProgress,
        Completed
    }
    [Table("MainTasks")]
    public class MainTask
    {
        [PrimaryKey]
        public int MainTaskId { get; set; }
        [ForeignKey(typeof(User))]
        public int user_id { get; set; }
        [ManyToOne]
        public User Users { get; set; }
        public string title { get; set; }
        public string description { get; set; } 
        
        public string subject { get; set; } 
        public string duedate { get; set; }
        public TaskStatus status { get; set; }

        public string started_at { get; set; }


    }
}
