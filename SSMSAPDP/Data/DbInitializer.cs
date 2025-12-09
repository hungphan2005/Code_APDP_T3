using SSMSAPDP.Models;
using System.Security.Cryptography;
using System.Text;

namespace SSMSAPDP.Data
{
    public static class DbInitializer
    {
        public static void Initialize(SSMSAPDPContext context)
        {
            context.Database.EnsureCreated();
            if (context.User.Any()) return; 

            // 1. Admin
            var admin = new User { Username = "admin", PasswordHash = HashPass("123456"), FullName = "Quản Trị Viên", Role = "Admin", Email = "admin@school.com", Phone = "0900000001" };
            context.User.Add(admin);

            // 2. Teacher
            var teacherUser = new User { Username = "teacher", PasswordHash = HashPass("123456"), FullName = "Thầy Giáo Ba", Role = "Teacher", Email = "teacher@school.com", Phone = "0900000002" };
            context.User.Add(teacherUser);
            context.SaveChanges();
            context.Teacher.Add(new Teacher { UserId = teacherUser.UserId, Department = "CNTT" });

            // 3. Student
            var studentUser = new User { Username = "student", PasswordHash = HashPass("123456"), FullName = "Trần Học Trò", Role = "Student", Email = "student@school.com", Phone = "0900000003" };
            context.User.Add(studentUser);
            context.SaveChanges();
            context.Student.Add(new Student { UserId = studentUser.UserId, Class = "K65-Software", Address = "Hà Nội", DOB = DateTime.Now.AddYears(-20) });

            context.SaveChanges();
        }

        private static string HashPass(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}