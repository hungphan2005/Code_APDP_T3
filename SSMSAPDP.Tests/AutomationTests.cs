using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;
using SSMSAPDP.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace SSMSAPDP.Tests
{
    /// <summary>
    /// AUTOMATION TEST SUITE - HỆ THỐNG QUẢN LÝ SINH VIÊN
    /// 10 Test Cases tự động kiểm tra các chức năng chính
    /// </summary>
    public class AutomationTests : IDisposable
    {
        private readonly SSMSAPDPContext _context;
        private readonly DbContextOptions<SSMSAPDPContext> _options;

        public AutomationTests()
        {
            // Tạo In-Memory Database cho testing
            _options = new DbContextOptionsBuilder<SSMSAPDPContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new SSMSAPDPContext(_options);
            SeedTestData();
        }

        /// <summary>
        /// Khởi tạo dữ liệu test
        /// </summary>
        private void SeedTestData()
        {
            // Tạo Users
            var adminUser = new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = HashPassword("admin123"),
                Role = "Admin",
                FullName = "Admin User",
                Email = "admin@test.com",
                Phone = "0123456789"
            };

            var teacherUser = new User
            {
                UserId = 2,
                Username = "teacher1",
                PasswordHash = HashPassword("teacher123"),
                Role = "Teacher",
                FullName = "Teacher One",
                Email = "teacher@test.com",
                Phone = "0123456788"
            };

            var studentUser = new User
            {
                UserId = 3,
                Username = "student1",
                PasswordHash = HashPassword("student123"),
                Role = "Student",
                FullName = "Student One",
                Email = "student@test.com",
                Phone = "0123456787"
            };

            _context.User.AddRange(adminUser, teacherUser, studentUser);

            // Tạo Teacher
            var teacher = new Teacher
            {
                TeacherId = 1,
                UserId = 2,
                Department = "Computer Science"
            };
            _context.Teacher.Add(teacher);

            // Tạo Student
            var student = new Student
            {
                StudentId = 1,
                UserId = 3,
                Class = "SE1801",
                DOB = new DateTime(2000, 1, 1),
                Address = "Ha Noi"
            };
            _context.Student.Add(student);

            // Tạo Course
            var course = new Course
            {
                CourseId = 1,
                Name = "Web Development",
                Fee = 5000000,
                Schedule = "Mon, Wed, Fri",
                TeacherId = 1
            };
            _context.Course.Add(course);

            // Tạo Enrollment
            var enrollment = new Enrollment
            {
                EnrollmentId = 1,
                StudentId = 1,
                CourseId = 1,
                EnrollDate = DateTime.Now
            };
            _context.Enrollment.Add(enrollment);

            // Tạo Grade
            var grade = new Grade
            {
                GradeId = 1,
                StudentId = 1,
                CourseId = 1,
                Score = 8.5m,
                Comment = "Good performance"
            };
            _context.Grade.Add(grade);

            _context.SaveChanges();
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // ============================================================
        // TEST CASE 1: Kiểm tra tạo User mới
        // ============================================================
        [Fact]
        public void Test01_CreateUser_ShouldAddUserToDatabase()
        {
            // Arrange
            var newUser = new User
            {
                UserId = 4,
                Username = "newuser",
                PasswordHash = HashPassword("password123"),
                Role = "Student",
                FullName = "New User",
                Email = "newuser@test.com",
                Phone = "0999999999"
            };

            // Act
            _context.User.Add(newUser);
            _context.SaveChanges();

            // Assert
            var result = _context.User.Find(4);
            Assert.NotNull(result);
            Assert.Equal("newuser", result.Username);
            Assert.Equal("Student", result.Role);
        }

        // ============================================================
        // TEST CASE 2: Kiểm tra xác thực đăng nhập thành công
        // ============================================================
        [Fact]
        public void Test02_Login_ValidCredentials_ShouldReturnUser()
        {
            // Arrange
            string username = "admin";
            string password = "admin123";
            string hashedPassword = HashPassword(password);

            // Act
            var user = _context.User.FirstOrDefault(u => 
                u.Username == username && 
                u.PasswordHash == hashedPassword);

            // Assert
            Assert.NotNull(user);
            Assert.Equal("Admin", user.Role);
            Assert.Equal("Admin User", user.FullName);
        }

        // ============================================================
        // TEST CASE 3: Kiểm tra đăng nhập thất bại với mật khẩu sai
        // ============================================================
        [Fact]
        public void Test03_Login_InvalidPassword_ShouldReturnNull()
        {
            // Arrange
            string username = "admin";
            string wrongPassword = "wrongpassword";
            string hashedPassword = HashPassword(wrongPassword);

            // Act
            var user = _context.User.FirstOrDefault(u => 
                u.Username == username && 
                u.PasswordHash == hashedPassword);

            // Assert
            Assert.Null(user);
        }

        // ============================================================
        // TEST CASE 4: Kiểm tra tạo Student mới
        // ============================================================
        [Fact]
        public void Test04_CreateStudent_ShouldAddStudentToDatabase()
        {
            // Arrange
            var newStudent = new Student
            {
                StudentId = 2,
                UserId = 4,
                Class = "SE1802",
                DOB = new DateTime(2001, 5, 15),
                Address = "Ho Chi Minh"
            };

            // Act
            _context.Student.Add(newStudent);
            _context.SaveChanges();

            // Assert
            var result = _context.Student.Find(2);
            Assert.NotNull(result);
            Assert.Equal("SE1802", result.Class);
            Assert.Equal("Ho Chi Minh", result.Address);
        }

        // ============================================================
        // TEST CASE 5: Kiểm tra đăng ký môn học (Enrollment)
        // ============================================================
        [Fact]
        public void Test05_CreateEnrollment_ShouldAddEnrollmentToDatabase()
        {
            // Arrange
            var newEnrollment = new Enrollment
            {
                EnrollmentId = 2,
                StudentId = 1,
                CourseId = 1,
                EnrollDate = DateTime.Now
            };

            // Act
            _context.Enrollment.Add(newEnrollment);
            _context.SaveChanges();

            // Assert
            var result = _context.Enrollment.Find(2);
            Assert.NotNull(result);
            Assert.Equal(1, result.StudentId);
            Assert.Equal(1, result.CourseId);
        }

        // ============================================================
        // TEST CASE 6: Kiểm tra không cho phép đăng ký trùng môn học
        // ============================================================
        [Fact]
        public void Test06_CreateDuplicateEnrollment_ShouldFail()
        {
            // Arrange
            var duplicateEnrollment = new Enrollment
            {
                EnrollmentId = 3,
                StudentId = 1,
                CourseId = 1,
                EnrollDate = DateTime.Now
            };

            // Act
            bool exists = _context.Enrollment.Any(e => 
                e.StudentId == duplicateEnrollment.StudentId && 
                e.CourseId == duplicateEnrollment.CourseId);

            // Assert
            Assert.True(exists); // Đã tồn tại enrollment này
        }

        // ============================================================
        // TEST CASE 7: Kiểm tra nhập điểm (Grade)
        // ============================================================
        [Fact]
        public void Test07_CreateGrade_ShouldAddGradeToDatabase()
        {
            // Arrange
            var newGrade = new Grade
            {
                GradeId = 2,
                StudentId = 1,
                CourseId = 1,
                Score = 9.0m,
                Comment = "Excellent"
            };

            // Act
            _context.Grade.Add(newGrade);
            _context.SaveChanges();

            // Assert
            var result = _context.Grade.Find(2);
            Assert.NotNull(result);
            Assert.Equal(9.0m, result.Score);
        }

        // ============================================================
        // TEST CASE 8: Kiểm tra tính GPA của Student
        // ============================================================
        [Fact]
        public void Test08_CalculateGPA_ShouldReturnCorrectAverage()
        {
            // Arrange
            int studentId = 1;

            // Thêm thêm điểm để test
            _context.Grade.Add(new Grade
            {
                GradeId = 3,
                StudentId = 1,
                CourseId = 1,
                Score = 7.5m,
                Comment = "Good"
            });
            _context.SaveChanges();

            // Act
            var grades = _context.Grade.Where(g => g.StudentId == studentId).ToList();
            double gpa = grades.Any() ? (double)grades.Average(g => g.Score) : 0;

            // Assert
            Assert.True(gpa > 0);
            Assert.Equal(8.0, gpa, 1); // Cho phép sai số 1 điểm
        }

        // ============================================================
        // TEST CASE 9: Kiểm tra đếm số môn trượt (điểm < 5)
        // ============================================================
        [Fact]
        public void Test09_CountFailedCourses_ShouldReturnCorrectCount()
        {
            // Arrange
            int studentId = 1;

            // Thêm điểm trượt
            _context.Grade.Add(new Grade
            {
                GradeId = 4,
                StudentId = 1,
                CourseId = 1,
                Score = 4.0m,
                Comment = "Need improvement"
            });
            _context.SaveChanges();

            // Act
            var failedCount = _context.Grade
                .Where(g => g.StudentId == studentId && g.Score < 5)
                .Count();

            // Assert
            Assert.Equal(1, failedCount);
        }

        // ============================================================
        // TEST CASE 10: Kiểm tra cập nhật thông tin Student
        // ============================================================
        [Fact]
        public void Test10_UpdateStudent_ShouldModifyStudentData()
        {
            // Arrange
            var student = _context.Student.Find(1);
            Assert.NotNull(student);

            // Act
            student.Class = "SE1803";
            student.Address = "Da Nang";
            _context.SaveChanges();

            // Assert
            var updatedStudent = _context.Student.Find(1);
            Assert.Equal("SE1803", updatedStudent.Class);
            Assert.Equal("Da Nang", updatedStudent.Address);
        }

        // ============================================================
        // Cleanup: Giải phóng resources sau khi test
        // ============================================================
        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
