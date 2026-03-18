using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Student_System.Models
{
    public enum ResourceType
    {
        Video,
        Presentation,
        Document ,
        Other
    }

    internal class Resources
    {
        [Key]
        public int ResourceId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        [Unicode(false)]
        public string Url { get; set; }
        public ResourceType ResourceType { get; set; }
        public int CourseId { get; set; }
        public Courses Course { get; set; }

    }
}
