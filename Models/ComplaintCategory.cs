using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EduConnectOrigin.Models
{
    public class ComplaintCategory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم التصنيف مطلوب")]
        public string Name { get; set; } // مثال: شكوى ضد الإدارة، صيانة، سلوكية

        // إذا كانت true تذهب للوزارة فوراً
        public bool IsDirectToMinistry { get; set; }

        // لربط التصنيف بالشكاوى التي تندرج تحته
        public virtual ICollection<Complaint> Complaints { get; set; }

        public ComplaintCategory()
        {
            Complaints = new HashSet<Complaint>();
        }
    }
}