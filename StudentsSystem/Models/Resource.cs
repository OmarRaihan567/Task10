using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace StudentsSystem.Models
{
    public enum ResourceType
    {
        Video,
        Presentation,
        Document,
        Link
    }
    public class Resource
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        [Unicode(false)]
        public string Url { get; set; }
        public enum ResourceType;
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }
    }
}
