# TÀI LIỆU HỆ THỐNG QUẢN LÝ SINH VIÊN (SSMSAPDP)

## 📋 TỔNG QUAN HỆ THỐNG

**Tên dự án:** SOF Student Management System (SSMSAPDP)  
**Công nghệ:** ASP.NET Core MVC, Entity Framework Core, SQL Server  
**Kiến trúc:** MVC Pattern với Authentication & Authorization

---

## 🎯 CÁC CHỨC NĂNG CHÍNH

### 1. **HỆ THỐNG XÁC THỰC (AuthController)**

#### Functions chính:
- `Login()` [GET/POST] - Đăng nhập hệ thống
- `Register()` [GET/POST] - Đăng ký tài khoản mới
- `Logout()` - Đăng xuất
- `AccessDenied()` - Trang từ chối truy cập
- `HashPassword()` - Mã hóa mật khẩu (SHA256)

#### Mô tả hoạt động:
- Sử dụng Cookie Authentication
- Hỗ trợ 3 vai trò: Admin, Teacher, Student
- Tự động tạo Student/Teacher record khi đăng ký
- Session timeout: 60 phút
- Chuyển hướng theo role sau khi đăng nhập thành công

---

### 2. **DASHBOARD (DashboardController)**

#### Functions chính:
- `Admin()` - Dashboard cho Admin
- `Teacher()` - Dashboard cho Teacher  
- `Student()` - Dashboard cho Student (hiển thị GPA, số môn học, môn trượt)

#### Mô tả hoạt động:
- Mỗi role có dashboard riêng
- Student dashboard tính toán:
  - Số môn đã đăng ký
  - Điểm trung bình (GPA)
  - Số môn trượt (điểm < 5)

---

### 3. **QUẢN LÝ SINH VIÊN (StudentsController)**

#### Functions chính:
- `Index()` - Danh sách sinh viên (Admin, Teacher)
- `Details(id)` - Chi tiết sinh viên (Admin, Teacher)
- `Create()` [GET/POST] - Thêm sinh viên mới (Admin)
- `Edit(id)` [GET/POST] - Sửa thông tin sinh viên (Admin)
- `Delete(id)` [GET/POST] - Xóa sinh viên (Admin)

#### Phân quyền:
- Admin: Full quyền (CRUD)
- Teacher: Chỉ xem (Read)
- Student: Không truy cập

---

### 4. **QUẢN LÝ GIÁO VIÊN (TeachersController)**

#### Functions chính:
- `Index()` - Danh sách giáo viên
- `Details(id)` - Chi tiết giáo viên
- `Create()` [GET/POST] - Thêm giáo viên (Admin)
- `Edit(id)` [GET/POST] - Sửa thông tin (Admin)
- `Delete(id)` [GET/POST] - Xóa giáo viên (Admin)

#### Phân quyền:
- Admin: Full quyền
- Teacher, Student: Chỉ xem

---

### 5. **QUẢN LÝ KHÓA HỌC (CoursesController)**

#### Functions chính:
- `Index()` - Danh sách khóa học (tất cả roles)
- `Create()` [GET/POST] - Tạo khóa học mới (Admin)

#### Mô tả hoạt động:
- Hiển thị thông tin giáo viên phụ trách
- Tất cả user có thể xem danh sách
- Chỉ Admin tạo khóa học mới

---

### 6. **QUẢN LÝ ĐĂNG KÝ MÔN HỌC (EnrollmentsController)**

#### Functions chính:
- `Index()` - Danh sách đăng ký
- `Create()` [GET/POST] - Đăng ký môn học

#### Mô tả hoạt động:
- Student: Tự đăng ký môn học cho bản thân
- Admin: Đăng ký cho bất kỳ sinh viên nào
- Kiểm tra trùng lặp đăng ký
- Tự động set ngày đăng ký
- Student được chuyển đến MySchedule sau khi đăng ký

---

### 7. **QUẢN LÝ ĐIỂM (GradesController)**

#### Functions chính:
- `Index()` - Danh sách điểm
- `MyGrades()` - Xem điểm của Student
- `Create()` [GET/POST] - Nhập điểm (Admin, Teacher)
- `Edit(id)` [GET/POST] - Sửa điểm (Admin, Teacher)
- `Delete(id)` [GET/POST] - Xóa điểm (Admin, Teacher)

#### Mô tả hoạt động:
- Student: Chỉ xem điểm của mình
- Teacher/Admin: Nhập và quản lý điểm
- Kiểm tra trùng lặp (1 sinh viên chỉ có 1 điểm/môn)
- Sắp xếp điểm theo thứ tự mới nhất

---

### 8. **QUẢN LÝ LỊCH HỌC (SchedulesController)**

#### Functions chính:
- `Index()` - Danh sách lịch học (Admin, Teacher)
- `MySchedule()` - Lịch học cá nhân (Student)
- `Create()` [GET/POST] - Tạo lịch học (Admin, Teacher)

#### Mô tả hoạt động:
- Student tự động chuyển đến MySchedule
- MySchedule chỉ hiển thị lịch các môn đã đăng ký
- Sắp xếp theo thứ trong tuần

---

### 9. **QUẢN LÝ HỌC PHÍ (TuitionsController)**

#### Functions chính:
- `Index()` - Danh sách học phí
- `MyTuition()` - Học phí cá nhân (Student)
- `Details(id)` - Chi tiết học phí
- `Create()` [GET/POST] - Tạo hóa đơn (Admin)
- `Edit(id)` [GET/POST] - Sửa hóa đơn (Admin)
- `Delete(id)` [GET/POST] - Xóa hóa đơn (Admin)
- `Pay(id)` [POST] - Thanh toán học phí (Student, Admin)

#### Mô tả hoạt động:
- Student: Xem và thanh toán học phí của mình
- Admin: Quản lý toàn bộ học phí
- Tự động cập nhật ngày thanh toán khi Pay
- Student chỉ thanh toán được học phí của mình

---

### 10. **QUẢN LÝ DỊCH VỤ TRỰC TUYẾN (OnlineServicesController)**

#### Functions chính:
- `Index()` - Danh sách yêu cầu dịch vụ
- `Create()` [GET/POST] - Tạo yêu cầu dịch vụ (Student)

#### Mô tả hoạt động:
- Student tạo yêu cầu dịch vụ trực tuyến
- Tự động set trạng thái "Pending"
- Tự động gán StudentId từ user đang đăng nhập
- Admin/Teacher xem tất cả yêu cầu
- Student chỉ xem yêu cầu của mình

---

### 11. **QUẢN LÝ PHẢN HỒI (FeedbacksController)**

#### Functions chính:
- `Index()` - Danh sách phản hồi
- `Create()` [GET/POST] - Gửi phản hồi

#### Mô tả hoạt động:
- Tất cả user có thể gửi feedback
- Chọn người nhận từ danh sách users (trừ bản thân)
- Admin xem tất cả feedback
- User thường chỉ xem feedback của mình
- Tự động set ngày tạo và UserId

---

### 12. **QUẢN LÝ NGƯỜI DÙNG (UsersController)**

#### Functions chính:
- `Index()` - Danh sách người dùng (Admin)
- `Details(id)` - Chi tiết người dùng
- `Create()` [GET/POST] - Tạo user mới (Admin)
- `Edit(id)` [GET/POST] - Sửa thông tin user (Admin)
- `Delete(id)` [GET/POST] - Xóa user (Admin)

#### Mô tả hoạt động:
- Chỉ Admin quản lý users
- Tự động hash password khi tạo
- Tự động tạo Student/Teacher record theo role
- Xóa cascade: xóa user sẽ xóa Student/Teacher liên quan

---

## 🔐 HỆ THỐNG PHÂN QUYỀN

### Admin
- Quản lý toàn bộ hệ thống
- CRUD: Users, Students, Teachers, Courses, Grades, Schedules, Tuitions
- Xem tất cả dữ liệu

### Teacher  
- Xem danh sách Students, Teachers
- Quản lý Grades (nhập/sửa điểm)
- Tạo Schedules
- Xem Courses

### Student
- Xem thông tin cá nhân
- Đăng ký môn học (Enrollments)
- Xem điểm (MyGrades)
- Xem lịch học (MySchedule)
- Xem và thanh toán học phí (MyTuition)
- Tạo yêu cầu dịch vụ (OnlineServices)
- Gửi Feedback

---

## 📊 CẤU TRÚC DỮ LIỆU

### Models chính:
1. **User** - Thông tin đăng nhập (Username, Password, Role, FullName, Email, Phone)
2. **Student** - Thông tin sinh viên (Class, DOB, Address)
3. **Teacher** - Thông tin giáo viên (Department)
4. **Course** - Khóa học (Name, Fee, Schedule, TeacherId)
5. **Enrollment** - Đăng ký môn học (StudentId, CourseId, EnrollDate)
6. **Grade** - Điểm số (StudentId, CourseId, Score)
7. **Schedule** - Lịch học (CourseId, DayOfWeek, StartTime, EndTime)
8. **Tuition** - Học phí (StudentId, CourseId, Amount, Paid, PaymentDate)
9. **OnlineService** - Dịch vụ trực tuyến (StudentId, ServiceType, Status, DateRequested)
10. **Feedback** - Phản hồi (UserId, TargetId, Content, DateCreated)

---

## 🚀 LUỒNG HOẠT ĐỘNG CHÍNH

### 1. Đăng ký & Đăng nhập
```
User → Register → Chọn Role → Tạo User + Student/Teacher → Login → Dashboard theo Role
```

### 2. Student đăng ký môn học
```
Student Login → Courses/Index → Enrollments/Create → Chọn Course → MySchedule
```

### 3. Teacher nhập điểm
```
Teacher Login → Grades/Create → Chọn Student + Course → Nhập Score → Save
```

### 4. Student xem điểm
```
Student Login → Dashboard (hiển thị GPA) → Grades/MyGrades → Xem chi tiết
```

### 5. Student thanh toán học phí
```
Student Login → Tuitions/MyTuition → Click Pay → Cập nhật Paid = true
```

### 6. Admin quản lý hệ thống
```
Admin Login → Dashboard → Quản lý Users/Students/Teachers/Courses/Grades/Tuitions
```

---

## 🔧 CẤU HÌNH HỆ THỐNG

### Authentication
- **Phương thức:** Cookie Authentication
- **Login Path:** /Auth/Login
- **Access Denied Path:** /Auth/AccessDenied
- **Session Timeout:** 60 phút

### Database
- **Provider:** SQL Server
- **Connection String:** Trong appsettings.json
- **Migrations:** Entity Framework Core Code First

### Seed Data
- Tự động khởi tạo dữ liệu mẫu qua DbInitializer
- Chạy khi ứng dụng start lần đầu

---

## 📱 GIAO DIỆN NGƯỜI DÙNG

### Layout chung
- Navbar với menu theo role
- Hiển thị tên user và nút Logout
- Responsive design

### Views theo module
- **Auth:** Login, Register, AccessDenied
- **Dashboard:** Admin, Teacher, Student
- **Students:** Index, Details, Create, Edit, Delete
- **Teachers:** Index, Details, Create, Edit, Delete
- **Courses:** Index, Create
- **Enrollments:** Index, Create
- **Grades:** Index, MyGrades, Create, Edit, Delete
- **Schedules:** Index, MySchedule, Create
- **Tuitions:** Index, MyTuition, Details, Create, Edit, Delete
- **OnlineServices:** Index, Create
- **Feedbacks:** Index, Create
- **Users:** Index, Details, Create, Edit, Delete

---

## 🛡️ BẢO MẬT

1. **Mã hóa mật khẩu:** SHA256 Hash
2. **Authorization:** Role-based với [Authorize] attribute
3. **Anti-Forgery Token:** Bảo vệ CSRF attacks
4. **Data Validation:** ModelState validation
5. **Access Control:** Kiểm tra ownership (Student chỉ xem dữ liệu của mình)

---

## 📝 LƯU Ý QUAN TRỌNG

1. Admin có quyền cao nhất, quản lý toàn bộ hệ thống
2. Teacher chỉ quản lý điểm và lịch học
3. Student chỉ xem và thao tác trên dữ liệu của mình
4. Mỗi Student chỉ có 1 điểm cho 1 môn học
5. Không thể đăng ký trùng môn học
6. Học phí chỉ thanh toán 1 lần (Paid = true)
7. Password được hash trước khi lưu database
8. Session timeout sau 60 phút không hoạt động

---

**Ngày tạo tài liệu:** December 9, 2025  
**Phiên bản:** 1.0
