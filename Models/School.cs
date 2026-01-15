using System.ComponentModel.DataAnnotations;

namespace EduConnectOrigin.Models
{
    public class School
    {
        public School()
        {
            // تهيئة القوائم لمنع NullReferenceException
            Students = new HashSet<Student>();
            Complaints = new HashSet<Complaint>();
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المدرسة مطلوب")]
        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        // علاقة: المدرسة الواحدة لها عدة طلاب
        public virtual ICollection<Student> Students { get; set; }

        // وعلاقة: المدرسة لها عدة شكاوى
        public virtual ICollection<Complaint> Complaints { get; set; }
    }
}
