using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using TaskManagerMVC.Context;

namespace TaskManagerMVC.Controllers
{
    public class TaskController(TasksContext context) : Controller()
    {
        private readonly TasksContext _context = context;

        public IActionResult Index()
        {
            var tasks = _context.Tasks.ToList();

            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Models.Task task)
        {
            if (ModelState.IsValid)
            {
                _context.Tasks.Add(task);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(task);
        }


        public IActionResult Edit(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null)
                return RedirectToAction(nameof(Index));

            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(Models.Task task)
        {
            var taskDB = _context.Tasks.Find(task.Id);

            taskDB.Name = task.Name;
            taskDB.Description = task.Description;
            taskDB.Date = task.Date;

            _context.Tasks.Update(taskDB);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        public IActionResult Detail(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null)
                return RedirectToAction(nameof(Index));

            return View(task);
        }


        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null)
                return RedirectToAction(nameof(Index));

            return View(task);
        }

        [HttpPost]
        public IActionResult Delete(Models.Task task)
        {
            var taskDB = _context.Tasks.Find(task.Id);
            
            _context.Tasks.Remove(taskDB);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}