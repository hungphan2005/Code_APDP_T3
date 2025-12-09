# HƯỚNG DẪN SỬ DỤNG HỆ THỐNG QUẢN LÝ SINH VIÊN

## 🎯 GIỚI THIỆU

Hệ thống Quản lý Sinh viên (SSMSAPDP) là ứng dụng web quản lý toàn diện các hoạt động học tập tại trường, bao gồm:
- Quản lý sinh viên, giáo viên
- Đăng ký môn học
- Quản lý điểm số
- Quản lý lịch học
- Quản lý học phí
- Dịch vụ trực tuyến
- Hệ thống phản hồi

---

## 👥 CÁC VAI TRÒ TRONG HỆ THỐNG

### 1. ADMIN (Quản trị viên)
**Quyền hạn:** Toàn quyền quản lý hệ thống

**Chức năng:**
- ✅ Quản lý người dùng (Users)
- ✅ Quản lý sinh viên (Students)
- ✅ Quản lý giáo viên (Teachers)
- ✅ Quản lý khóa học (Courses)
- ✅ Quản lý đăng ký môn học (Enrollments)
- ✅ Quản lý điểm số (Grades)
- ✅ Quản lý lịch học (Schedules)
- ✅ Quản lý học phí (Tuitions)
- ✅ Xem yêu cầu dịch vụ (Online Services)
- ✅ Xem tất cả phản hồi (Feedbacks)

### 2. TEACHER (Giáo viên)
**Quyền hạn:** Quản lý học tập

**Chức năng:**
- ✅ Xem danh sách sinh viên
- ✅ Xem danh sách giáo viên
- ✅ Nhập và sửa điểm (Grades)
- ✅ Tạo lịch học (Schedules)
- ✅ Xem khóa học
- ✅ Gửi phản hồi

### 3. STUDENT (Sinh viên)
**Quyền hạn:** Quản lý học tập cá nhân

**Chức năng:**
- ✅ Xem thông tin cá nhân
- ✅ Đăng ký môn học
- ✅ Xem điểm số của mình
- ✅ Xem lịch học của mình
- ✅ Xem và thanh toán học phí
- ✅ Tạo yêu cầu dịch vụ trực tuyến
- ✅ Gửi phản hồi

---

## 🚀 HƯỚNG DẪN SỬ DỤNG CHI TIẾT

### 📝 1. ĐĂNG KÝ TÀI KHOẢN

**Bước 1:** Truy cập trang đăng ký
- URL: `/Auth/Register`
- Hoặc click "Register" trên trang Login

**Bước 2:** Điền thông tin
- Username (tên đăng nhập)
- Password (mật khẩu)
- Full Name (họ tên đầy đủ)
- Email
- Phone (số điện thoại)
- Role (vai trò: Admin/Teacher/Student)

**Bước 3:** Click "Register"
- Hệ thống tự động tạo tài khoản
- Nếu chọn Student → tạo thêm Student record
- Nếu chọn Teacher → tạo thêm Teacher record

**Bước 4:** Chuyển đến trang Login

---

### 🔐 2. ĐĂNG NHẬP

**Bước 1:** Truy cập trang đăng nhập
- URL: `/Auth/Login`

**Bước 2:** Nhập thông tin
- Username
- Password

**Bước 3:** Click "Login"
- Hệ thống xác thực thông tin
- Tạo Cookie Authentication (60 phút)
- Chuyển đến Dashboard theo role:
  - Admin → `/Dashboard/Admin`
  - Teacher → `/Dashboard/Teacher`
  - Student → `/Dashboard/Student`

---

### 📊 3. DASHBOARD (Trang chủ)

#### 🔴 Admin Dashboard
**Hiển thị:**
- Tổng quan hệ thống
- Menu quản lý:
  - Users
  - Students
  - Teachers
  - Courses
  - Enrollments
  - Grades
  - Schedules
  - Tuitions
  - Online Services
  - Feedbacks

#### 🟡 Teacher Dashboard
**Hiển thị:**
- Thông tin giáo viên
- Menu:
  - Students (xem)
  - Teachers (xem)
  - Grades (nhập/sửa điểm)
  - Schedules (tạo lịch)
  - Courses (xem)
  - Feedbacks (gửi)

#### 🟢 Student Dashboard
**Hiển thị:**
- Thông tin cá nhân
- **Số môn đã đăng ký** (Course Count)
- **Điểm trung bình** (GPA)
- **Số môn trượt** (điểm < 5)
- Menu:
  - My Grades (điểm của tôi)
  - My Schedule (lịch học)
  - My Tuition (học phí)
  - Enrollments (đăng ký môn)
  - Online Services (dịch vụ)
  - Feedbacks (phản hồi)

---

### 📚 4. ĐĂNG KÝ MÔN HỌC (STUDENT)

**Bước 1:** Xem danh sách khóa học
- Menu: Courses → Index
- Xem thông tin: Tên môn, Học phí, Giáo viên

**Bước 2:** Đăng ký môn học
- Menu: Enrollments → Create
- Chọn Course từ dropdown
- Click "Enroll"

**Bước 3:** Xác nhận
- Hệ thống kiểm tra trùng lặp
- Nếu OK → Lưu đăng ký
- Tự động chuyển đến My Schedule

**Bước 4:** Xem lịch học
- Menu: Schedules → My Schedule
- Hiển thị lịch các môn đã đăng ký
- Sắp xếp theo thứ trong tuần

---

### 📝 5. NHẬP ĐIỂM (TEACHER/ADMIN)

**Bước 1:** Vào quản lý điểm
- Menu: Grades → Create

**Bước 2:** Chọn thông tin
- Student (chọn sinh viên)
- Course (chọn môn học)
- Score (nhập điểm)

**Bước 3:** Click "Save"
- Hệ thống kiểm tra trùng lặp
- Nếu OK → Lưu điểm

**Lưu ý:**
- 1 sinh viên chỉ có 1 điểm cho 1 môn
- Có thể Edit/Delete điểm đã nhập

---

### 📊 6. XEM ĐIỂM (STUDENT)

**Cách 1:** Từ Dashboard
- Xem GPA (điểm trung bình)
- Xem số môn trượt

**Cách 2:** Xem chi tiết
- Menu: Grades → My Grades
- Hiển thị:
  - Tên môn học
  - Điểm số
  - Sắp xếp mới nhất trên đầu

---

### 📅 7. XEM LỊCH HỌC (STUDENT)

**Bước 1:** Vào My Schedule
- Menu: Schedules → My Schedule

**Bước 2:** Xem thông tin
- Tên môn học
- Thứ trong tuần
- Giờ bắt đầu - Giờ kết thúc
- Phòng học

**Lưu ý:**
- Chỉ hiển thị lịch các môn đã đăng ký
- Sắp xếp theo thứ

---

### 💰 8. QUẢN LÝ HỌC PHÍ

#### 🟢 Student - Xem và thanh toán

**Bước 1:** Xem học phí
- Menu: Tuitions → My Tuition
- Hiển thị:
  - Tên môn học
  - Số tiền
  - Trạng thái (Paid/Unpaid)
  - Ngày thanh toán

**Bước 2:** Thanh toán
- Click nút "Pay" trên hóa đơn chưa thanh toán
- Xác nhận thanh toán
- Hệ thống cập nhật:
  - Paid = true
  - PaymentDate = ngày hiện tại

#### 🔴 Admin - Quản lý học phí

**Tạo hóa đơn:**
- Menu: Tuitions → Create
- Chọn Student
- Chọn Course
- Nhập Amount (số tiền)
- Chọn Paid (đã thanh toán hay chưa)
- Click "Save"

**Sửa/Xóa hóa đơn:**
- Tuitions → Index
- Click Edit/Delete trên hóa đơn cần sửa/xóa

---

### 🌐 9. DỊCH VỤ TRỰC TUYẾN (STUDENT)

**Bước 1:** Tạo yêu cầu
- Menu: Online Services → Create

**Bước 2:** Điền thông tin
- Service Type (loại dịch vụ)
- Description (mô tả chi tiết)

**Bước 3:** Click "Submit"
- Hệ thống tự động:
  - Gán StudentId
  - Set Status = "Pending"
  - Set DateRequested = ngày hiện tại

**Bước 4:** Theo dõi
- Menu: Online Services → Index
- Xem trạng thái yêu cầu

---

### 💬 10. GỬI PHẢN HỒI (TẤT CẢ ROLES)

**Bước 1:** Tạo feedback
- Menu: Feedbacks → Create

**Bước 2:** Chọn người nhận
- Target (chọn từ dropdown)
- Danh sách hiển thị: Tên + Role
- Không hiển thị bản thân

**Bước 3:** Viết nội dung
- Content (nội dung phản hồi)

**Bước 4:** Click "Send"
- Hệ thống tự động:
  - Gán UserId (người gửi)
  - Set DateCreated = ngày hiện tại

**Xem feedback:**
- Menu: Feedbacks → Index
- Admin: Xem tất cả
- User thường: Chỉ xem của mình

---

### 👤 11. QUẢN LÝ NGƯỜI DÙNG (ADMIN)

**Xem danh sách:**
- Menu: Users → Index
- Hiển thị: Username, FullName, Email, Phone, Role

**Tạo user mới:**
- Users → Create
- Điền thông tin (giống Register)
- Click "Create"
- Hệ thống tự động:
  - Hash password
  - Tạo Student/Teacher record nếu cần

**Sửa user:**
- Users → Edit
- Cập nhật thông tin
- Click "Save"

**Xóa user:**
- Users → Delete
- Xác nhận xóa
- Hệ thống tự động xóa Student/Teacher liên quan

---

### 👨‍🎓 12. QUẢN LÝ SINH VIÊN (ADMIN)

**Xem danh sách:**
- Menu: Students → Index
- Hiển thị: StudentId, UserId, Class, DOB, Address

**Thêm sinh viên:**
- Students → Create
- Điền: UserId, Class, DOB, Address
- Click "Create"

**Sửa/Xóa:**
- Students → Edit/Delete
- Cập nhật hoặc xóa thông tin

**Lưu ý:**
- Teacher có thể xem nhưng không sửa/xóa

---

### 👨‍🏫 13. QUẢN LÝ GIÁO VIÊN (ADMIN)

**Xem danh sách:**
- Menu: Teachers → Index
- Hiển thị: TeacherId, UserId, Department

**Thêm giáo viên:**
- Teachers → Create
- Điền: UserId, Department
- Click "Create"

**Sửa/Xóa:**
- Teachers → Edit/Delete
- Cập nhật hoặc xóa thông tin

---

### 📖 14. QUẢN LÝ KHÓA HỌC (ADMIN)

**Xem danh sách:**
- Menu: Courses → Index
- Hiển thị: Name, Fee, Schedule, Teacher

**Tạo khóa học:**
- Courses → Create
- Điền:
  - Name (tên môn)
  - Fee (học phí)
  - Schedule (lịch học)
  - TeacherId (giáo viên phụ trách)
- Click "Create"

---

### 📅 15. QUẢN LÝ LỊCH HỌC (ADMIN/TEACHER)

**Xem danh sách:**
- Menu: Schedules → Index
- Hiển thị tất cả lịch học

**Tạo lịch:**
- Schedules → Create
- Điền:
  - CourseId (môn học)
  - DayOfWeek (thứ)
  - StartTime (giờ bắt đầu)
  - EndTime (giờ kết thúc)
  - Room (phòng học)
- Click "Create"

---

## 🔒 BẢO MẬT & PHÂN QUYỀN

### Nguyên tắc bảo mật:
1. **Mật khẩu:** Được mã hóa SHA256 trước khi lưu
2. **Session:** Timeout sau 60 phút không hoạt động
3. **CSRF Protection:** Tất cả form có Anti-Forgery Token
4. **Authorization:** Kiểm tra role trước khi truy cập
5. **Ownership:** Student chỉ xem/sửa dữ liệu của mình

### Phân quyền truy cập:
| Chức năng | Admin | Teacher | Student |
|-----------|-------|---------|---------|
| Users | CRUD | - | - |
| Students | CRUD | Read | - |
| Teachers | CRUD | Read | - |
| Courses | CRUD | Read | Read |
| Enrollments | CRUD | Read | Create (own) |
| Grades | CRUD | CRUD | Read (own) |
| Schedules | CRUD | CRUD | Read (own) |
| Tuitions | CRUD | - | Read + Pay (own) |
| Online Services | Read | Read | CRUD (own) |
| Feedbacks | Read All | CRUD (own) | CRUD (own) |

---

## ⚠️ LƯU Ý QUAN TRỌNG

### Khi sử dụng hệ thống:
1. ✅ Đăng xuất khi không sử dụng
2. ✅ Không chia sẻ mật khẩu
3. ✅ Kiểm tra thông tin trước khi Submit
4. ✅ Student chỉ đăng ký môn 1 lần
5. ✅ Học phí chỉ thanh toán 1 lần
6. ✅ Điểm chỉ có 1 cho mỗi môn

### Xử lý lỗi:
- **Access Denied:** Không có quyền truy cập → Liên hệ Admin
- **Not Found:** Dữ liệu không tồn tại → Kiểm tra lại
- **Duplicate:** Dữ liệu trùng lặp → Kiểm tra trước khi tạo
- **Validation Error:** Dữ liệu không hợp lệ → Điền đúng format

---

## 📞 HỖ TRỢ

Nếu gặp vấn đề, vui lòng:
1. Kiểm tra quyền truy cập của bạn
2. Đọc lại hướng dẫn sử dụng
3. Liên hệ Admin để được hỗ trợ
4. Sử dụng chức năng Feedback để báo lỗi

---

**Chúc bạn sử dụng hệ thống hiệu quả!** 🎓
