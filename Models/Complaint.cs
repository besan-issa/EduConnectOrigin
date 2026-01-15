using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduConnectOrigin.Models
{
    public class Complaint
    {
        public Complaint()
        {
            Attachments = new HashSet<Attachment>();
            Status = "New";
            CreatedAt = DateTime.Now;
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان الشكوى مطلوب")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "وصف الشكوى مطلوب")]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? EscalatedAt { get; set; }

        // New, InProgress, Resolved, Escalated, Closed
        public string Status { get; set; }

        // الربط مع الطالب
        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; }

        // الربط مع التصنيف
        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual ComplaintCategory Category { get; set; }

        // المدرسة المعنية
        [Required]
        public int SchoolId { get; set; }
        [ForeignKey("SchoolId")]
        public virtual School School { get; set; }

        // الربط مع ولي الأمر (هذا ما قمنا بإضافته لإصلاح الخطأ)
        [Required]
        public string ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual ApplicationUser Parent { get; set; }

        // قائمة المرفقات
        public virtual ICollection<Attachment> Attachments { get; set; }
    }
}