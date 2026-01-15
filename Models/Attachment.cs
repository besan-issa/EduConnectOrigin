using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduConnectOrigin.Models
{
    public class Attachment
    {
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; } // المسار الفيزيائي على السيرفر

        public string ContentType { get; set; } // مثل image/png أو application/pdf

        [Required]
        public int ComplaintId { get; set; }

        [ForeignKey("ComplaintId")]
        public virtual Complaint Complaint { get; set; }

    }
}