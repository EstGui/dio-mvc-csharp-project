using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace TaskManagerMVC.Context
{
    public class TasksContext(DbContextOptions<TasksContext> options) : DbContext(options)
    {
        public DbSet<Models.Task> Tasks { get; set; }
    }
}