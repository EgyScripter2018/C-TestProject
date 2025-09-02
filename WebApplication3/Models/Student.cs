using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication3.Models
{
    public class Student
    {
        public Student(int Sid,String Sname,int Sage) {
            this.Name = Sname;
            this.Age = Sage;
            this.Id = Sid;
        
        }
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }
    }
}