using System;
using System.ComponentModel.DataAnnotations;

namespace EduConnectOrigin.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } // عنوان التنبيه (مثلاً: تم الرد على شكواك)

        [Required]
        public string Message { get; set; } // نص التنبيه بالتفصيل

        public DateTime CreatedAt { get; set; } = DateTime.Now; // وقت التنبيه

        public bool IsRead { get; set; } = false; // هل قرأ ولي الأمر التنبيه؟

        // ربط التنبيه بولي الأمر (المستخدم)
        public string UserId { get; set; }

        // نوع التنبيه لتغيير اللون (Success, Warning, Info, Danger)
        public string Type { get; set; }
    }
}