using SQLite;
using SQLiteNetExtensions.Attributes;
using SQLiteNetExtensionsAsync;
using System;
using System.Collections.Generic;
using System.Text;


namespace MiniProjectt.Models
{
    public enum subTaskStatus
    {
        Pending,
        InProgress,
        Completed
    }
    [Table("SubTasks")]

    public class SubTask
   {
        [PrimaryKey]
        public int Subtask_id { get; set; }
        [ForeignKey(typeof(MainTask))]
        public int main_task_id { get; set; }
        [ManyToOne]
       public MainTask MainTasks { get; set; }
        public string title { get; set; }   
       public string description { get; set; }
            public int estimated_minutes { get; set; }
        public subTaskStatus status { get; set; }
        public string completed_at { get; set; }


    }
}
