using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduConnectOrigin.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        // الدور: Parent, SchoolAdmin, MinistryAdmin
        public string UserRole { get; set; }

        // إذا كان المستخدم مدير مدرسة، نربطه بمدرسته
        public int? SchoolId { get; set; }

        [ForeignKey("SchoolId")]
        public virtual School School { get; set; }
    }
}