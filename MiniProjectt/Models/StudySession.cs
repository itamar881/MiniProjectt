using SQLite;
using SQLiteNetExtensions.Attributes;
using SQLiteNetExtensionsAsync;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProjectt.Models
{
    public enum timerStatus
    {
        Active,
        Paused,
        Stopped
    }
    [Table("StudySessions")]
    public class StudySession
    {
        [PrimaryKey]
        public int SessionId { get; set; }
        [ForeignKey(typeof(User))]
        public int user_id { get; set; }
        [ManyToOne]
        public User Users { get; set; }
        [ForeignKey(typeof(SubTask))]
        public int subtask_id { get; set; }
        [ManyToOne]
        public SubTask SubTasks { get; set; }   

        public string start_time { get; set; }
        public string end_time { get; set; }
        public int total_minutes { get; set; }  
        public timerStatus timer_status { get; set; }



    }
}
