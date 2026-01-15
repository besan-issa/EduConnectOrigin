using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace EduConnectOrigin.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الطالب مطلوب")]
        public string FullName { get; set; }

        // ربط الطالب بالمدرسة
        [Required]
        public int SchoolId { get; set; }
        [ForeignKey("SchoolId")]
        public virtual School School { get; set; }

        // ربط الطالب بولي أمره
        [Required]
        public string ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual ApplicationUser Parent { get; set; }

        // ربط الطالب بالشكاوى الخاصة به
        public virtual ICollection<Complaint> Complaints { get; set; }

        public Student()
        {
            Complaints = new HashSet<Complaint>();
        }
    }
}