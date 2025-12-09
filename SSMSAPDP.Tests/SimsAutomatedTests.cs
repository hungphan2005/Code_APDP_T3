/*
using Microsoft.VisualStudio.TestPlatform.Utilities.Helpers;
// Đảm bảo bạn đã Reference Project chính SSMSAPDP
using SSMSAPDP.Helpers;
using SSMSAPDP.Models;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit; // Thư viện kiểm thử xUnit

namespace SSMSAPDP.Tests
{
    // Class chứa toàn bộ các bài test tự động
    public class SimsAutomatedTests
    {
        // -----------------------------------------------------------
        // a) TestReadFile<T>: Kiểm tra đọc file CSV
        // -----------------------------------------------------------
        [Fact]
        public void TestReadFile_Student_ShouldReturnList()
        {
            // 1. Arrange (Thiết lập dữ liệu giả)
            string filePath = "test_students.csv";
            string csvContent = "S001,Nguyen Van A,Computing\nS002,Tran Thi B,Business";
            File.WriteAllText(filePath, csvContent); // Tạo file thật để test

            var fileHelper = new FileHelper();

            // 2. Act (Thực thi hành động đọc file)
            List<Student> result = fileHelper.ReadFile<Student>(filePath);

            // 3. Assert (Kiểm tra kết quả)
            Assert.NotNull(result);                 // Danh sách không được null
            Assert.Equal(2, result.Count);          // Phải đọc được đúng 2 sinh viên
            Assert.Equal("S001", result[0].StudentID); // ID sinh viên đầu tiên phải đúng

            // Cleanup (Dọn dẹp file rác sau khi test xong)
            if (File.Exists(filePath)) File.Delete(filePath);
        }

        // -----------------------------------------------------------
        // b) TestDeleteObject<T>: Kiểm tra xóa đối tượng
        // -----------------------------------------------------------
        [Fact]
        public void TestDeleteObject_ShouldRemoveItem()
        {
            // 1. Arrange
            string filePath = "test_delete.csv";
            string csvContent = "S001,A,Major1\nS002,B,Major2\nS003,C,Major3";
            File.WriteAllText(filePath, csvContent);

            var deleteHelper = new DeleteHelper<Student>();

            // 2. Act (Xóa sinh viên S002)
            deleteHelper.Delete(filePath, "S002");

            // Đọc lại file để kiểm chứng
            var fileHelper = new FileHelper();
            List<Student> result = fileHelper.ReadFile<Student>(filePath);

            // 3. Assert
            Assert.Equal(2, result.Count); // Ban đầu 3, xóa 1 thì phải còn 2
            // Kiểm tra chắc chắn rằng S002 không còn trong danh sách
            Assert.DoesNotContain(result, s => s.StudentID == "S002");

            // Cleanup
            if (File.Exists(filePath)) File.Delete(filePath);
        }

        // -----------------------------------------------------------
        // c) TeacherTest: Kiểm tra nghiệp vụ giáo viên (Nhập điểm)
        // -----------------------------------------------------------
        [Fact]
        public void Teacher_EnterScore_ValidScore_ShouldUpdate()
        {
            // 1. Arrange
            var teacher = new Teacher { TeacherID = "T01", Name = "Mr. Thinh" };

            // 2. Act (Nhập điểm hợp lệ 8.5)
            bool isSuccess = teacher.EnterScore("S001", "C#", 8.5);

            // 3. Assert
            Assert.True(isSuccess); // Mong đợi trả về true
        }

        [Fact]
        public void Teacher_EnterScore_InvalidScore_ShouldFail()
        {
            // 1. Arrange
            var teacher = new Teacher();

            // 2. Act & Assert (Nhập điểm âm -5.0)
            // Mong đợi hệ thống ném ra lỗi ArgumentException
            Assert.Throws<ArgumentException>(() => teacher.EnterScore("S001", "C#", -5.0));
        }

        // -----------------------------------------------------------
        // d) StudentTest: Kiểm tra nghiệp vụ sinh viên (Xem điểm)
        // -----------------------------------------------------------
        [Fact]
        public void Student_ViewScore_ShouldReturnScores()
        {
            // 1. Arrange
            var student = new Student { StudentID = "S001" };

            // 2. Act
            var scores = student.ViewScore();

            // 3. Assert
            Assert.NotNull(scores);     // Danh sách điểm không được null
            Assert.NotEmpty(scores);    // Phải có dữ liệu điểm
        }

        // -----------------------------------------------------------
        // e) AdminTest: Kiểm tra nghiệp vụ Admin (Tạo User)
        // -----------------------------------------------------------
        [Fact]
        public void Admin_CreateUser_ShouldCreateFileEntry()
        {
            // 1. Arrange
            var admin = new Admin();
            var newUser = new Teacher { TeacherID = "T99", Name = "New Teacher" };
            string filePath = "teachers_test.csv";

            // 2. Act (Admin tạo user mới)
            admin.CreateUser(newUser, filePath);

            // 3. Assert (Đọc file xem có dữ liệu vừa tạo không)
            string content = File.ReadAllText(filePath);
            Assert.Contains("T99", content);
            Assert.Contains("New Teacher", content);

            // Cleanup
            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}
*/