using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskManagerMVC.Models
{
    public class Task
    {
        public int Id{ get; set; }
        public string Name{ get; set; }
        public string Description{ get; set; }
        public DateTime Date{ get; set; }
        // public TaskStatus status = TaskStatus.NotStarted;

        public enum TaskStatus
        {
            NotStarted = 0,
            InProgress = 1,
            Completed = 2,
            Overdue = 3,
            Canceled = 4
        }
    }
}