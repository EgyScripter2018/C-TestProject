using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }


        public ActionResult Test()
        {
            List<Student> students = new List<Student>();
            students.Add(new Student(1, "Ahmed", 38));
            students.Add(new Student(2, "Lamiaa", 35));
            students.Add(new Student(3, "Yahia", 8));
            students.Add(new Student(4, "Youssef", 5));
            students.Add(new Student(5, "Safiaa", 2));
            



            ViewBag.Students = students;

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}