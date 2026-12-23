using SQLite;
using SQLiteNetExtensions.Attributes;
using SQLiteNetExtensionsAsync;
using System;
using System.Collections.Generic;
using System.Text;
namespace MiniProjectt.Models
{
    public enum AnalysisStatus
    {
        Approved, 
        Partially_Approved,
        Accepted,   
    }
    [Table("VerificationLogs")]
    public class VerificationLog
    {
        [PrimaryKey]
        public int log_id { get; set; }
        [ForeignKey(typeof(StudySession))]
        public int SessionId { get; set; }
        [ManyToOne]
            public StudySession Sessions { get; set; }
        

        public string photo_url { get; set; }
        public AnalysisStatus ai_analayis_status
        {
            get; set;
        }
        public string feedback { get; set; }    
        public int reward_minutes_earned { get; set; }  
        public string time_verified { get; set; }

    }
}
