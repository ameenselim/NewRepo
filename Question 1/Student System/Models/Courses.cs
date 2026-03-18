using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Student_System.Models
{
    internal class Courses
    {
        [Key]
        public int CourseId { get; set; }

        [Column(TypeName="nVarchar(80)")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Decimal Price { get; set; }

        public ICollection<StudentCourses> studentCourses { get; set; } = new List<StudentCourses>();

        public ICollection<Homework> Homeworks { get; } = new List<Homework>();
        public ICollection<Resources> Resourses { get; } = new List<Resources>();

    }
}
