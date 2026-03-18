using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Student_System.Models
{
    internal class Students
    {
        [Key]
        public int StudentId { get; set; }
        
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(10)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }
        public DateTime? DOF { get; set; }
        public DateTime RegisteredOn { get; set; }

        public ICollection<StudentCourses> studentCourses { get; set; } =new List<StudentCourses> ();

        public ICollection<Homework> Homeworks { get; } = new List<Homework>();


    }
}
