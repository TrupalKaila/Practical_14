using Practical_14.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Practical_14.Controllers
{
    public class EmployeeController : Controller
    {
        //   Create a listing page that lists all the records from the table
        public ActionResult Index(int page = 1)
        {
            int pageSize = 10;   // 10 records per page

            using (var context = new EmployeeDBContext())
            {
                var query = context.Employees.OrderBy(e => e.Id);

                int totalRecords = query.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var employees = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;

                return View(employees);
            }
        }


        //   The “Create New” link should open a page that helps users to insert a record into the database.

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                using (var context = new EmployeeDBContext())
                {
                    context.Employees.Add(employee);
                    context.SaveChanges();
                    return RedirectToAction("Details");
                }
            }
            return View(employee);
        }
        // On click of the “Edit” link, the user should be displayed a page that can update the records
        public ActionResult Edit(int id)
        {
            using (var context = new EmployeeDBContext())
            {
                var employee = context.Employees.Find(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }
                return View(employee);
            }
        }
        [HttpPost]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                using (var context = new EmployeeDBContext())
                {
                    context.Entry(employee).State = System.Data.Entity.EntityState.Modified;
                    context.SaveChanges();
                    return RedirectToAction("Details");
                }
            }
            return View(employee);
        }
        // On click of the “Delete” link, the user should be asked for confirmation with Yes/No button & on click of Yes button that record should be deleted.
        public ActionResult Delete(int id)
        {
            using (var context = new EmployeeDBContext())
            {
                var employee = context.Employees.Find(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }
                return View(employee);
            }
        }
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            using (var context = new EmployeeDBContext())
            {
                var employee = context.Employees.Find(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }
                context.Employees.Remove(employee);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        public ActionResult Details(int id)
        {
            using (var context = new EmployeeDBContext())
            {
                var employee = context.Employees.Find(id);
                if (employee == null)
                {
                    return HttpNotFound();
                }
                return View(employee);
            }
        }
        public ActionResult SearchAjax(string keyword)
        {
            using (var context = new EmployeeDBContext())
            {
                var results = context.Employees
                    .Where(e => e.Name.Contains(keyword))
                    .OrderBy(e => e.Id)
                    .ToList();

                return PartialView("_EmployeeList", results);
            }
        }


    }
}