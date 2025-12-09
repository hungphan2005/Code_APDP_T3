# DANH SÁCH CÁC FUNCTIONS CHÍNH TRONG HỆ THỐNG

## 📂 AuthController.cs
**Đường dẫn:** `Data/Controllers/AuthController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Login()` | GET | Anonymous | Hiển thị trang đăng nhập |
| `Login(LoginVM model)` | POST | Anonymous | Xử lý đăng nhập, tạo Cookie Authentication |
| `Register()` | GET | Anonymous | Hiển thị form đăng ký |
| `Register(RegisterVM model)` | POST | Anonymous | Xử lý đăng ký user mới + tạo Student/Teacher |
| `Logout()` | GET | Authenticated | Đăng xuất, xóa cookie |
| `AccessDenied()` | GET | Authenticated | Hiển thị trang từ chối truy cập |

### Private Methods:
| Function | Mô tả |
|----------|-------|
| `HashPassword(string password)` | Mã hóa password bằng SHA256 |

---

## 📂 DashboardController.cs
**Đường dẫn:** `Data/Controllers/DashboardController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Admin()` | GET | Admin | Dashboard cho Admin |
| `Teacher()` | GET | Teacher | Dashboard cho Teacher |
| `Student()` | GET | Student | Dashboard cho Student (tính GPA, số môn, môn trượt) |

---

## 📂 StudentsController.cs
**Đường dẫn:** `Data/Controllers/StudentsController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Admin, Teacher | Danh sách tất cả sinh viên |
| `Details(int? id)` | GET | Admin, Teacher | Chi tiết 1 sinh viên |
| `Create()` | GET | Admin | Form tạo sinh viên mới |
| `Create(Student student)` | POST | Admin | Xử lý tạo sinh viên |
| `Edit(int? id)` | GET | Admin | Form sửa thông tin sinh viên |
| `Edit(int id, Student student)` | POST | Admin | Xử lý cập nhật sinh viên |
| `Delete(int? id)` | GET | Admin | Xác nhận xóa sinh viên |
| `DeleteConfirmed(int id)` | POST | Admin | Xử lý xóa sinh viên |

### Private Methods:
| Function | Mô tả |
|----------|-------|
| `StudentExists(int id)` | Kiểm tra sinh viên có tồn tại |

---

## 📂 TeachersController.cs
**Đường dẫn:** `Data/Controllers/TeachersController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách giáo viên |
| `Details(int? id)` | GET | Authenticated | Chi tiết giáo viên |
| `Create()` | GET | Admin | Form tạo giáo viên |
| `Create(Teacher teacher)` | POST | Admin | Xử lý tạo giáo viên |
| `Edit(int? id)` | GET | Admin | Form sửa giáo viên |
| `Edit(int id, Teacher teacher)` | POST | Admin | Xử lý cập nhật giáo viên |
| `Delete(int? id)` | GET | Admin | Xác nhận xóa giáo viên |
| `DeleteConfirmed(int id)` | POST | Admin | Xử lý xóa giáo viên |

---

## 📂 CoursesController.cs
**Đường dẫn:** `Data/Controllers/CoursesController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách khóa học (kèm Teacher) |
| `Create()` | GET | Admin | Form tạo khóa học |
| `Create(Course course)` | POST | Admin | Xử lý tạo khóa học |

---

## 📂 EnrollmentsController.cs
**Đường dẫn:** `Data/Controllers/EnrollmentsController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách đăng ký (Student: chỉ của mình) |
| `Create()` | GET | Authenticated | Form đăng ký môn học |
| `Create(Enrollment enrollment)` | POST | Authenticated | Xử lý đăng ký (Student tự đăng ký, Admin đăng ký cho SV) |

**Đặc biệt:**
- Student tự động gán StudentId từ user đăng nhập
- Kiểm tra trùng lặp đăng ký
- Student chuyển đến MySchedule sau khi đăng ký thành công

---

## 📂 GradesController.cs
**Đường dẫn:** `Data/Controllers/GradesController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách điểm (Student: chỉ của mình) |
| `MyGrades()` | GET | Student | Xem điểm cá nhân (sắp xếp mới nhất) |
| `Create()` | GET | Admin, Teacher | Form nhập điểm |
| `Create(Grade grade)` | POST | Admin, Teacher | Xử lý nhập điểm (kiểm tra trùng) |
| `Edit(int? id)` | GET | Admin, Teacher | Form sửa điểm |
| `Edit(int id, Grade grade)` | POST | Admin, Teacher | Xử lý cập nhật điểm |
| `Delete(int? id)` | GET | Admin, Teacher | Xác nhận xóa điểm |
| `DeleteConfirmed(int id)` | POST | Admin, Teacher | Xử lý xóa điểm |

### Private Methods:
| Function | Mô tả |
|----------|-------|
| `LoadDropdowns(int? selectedStudent, int? selectedCourse)` | Load danh sách Student và Course cho dropdown |

---

## 📂 SchedulesController.cs
**Đường dẫn:** `Data/Controllers/SchedulesController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách lịch học (Student auto redirect MySchedule) |
| `MySchedule()` | GET | Student | Lịch học cá nhân (chỉ môn đã đăng ký) |
| `Create()` | GET | Admin, Teacher | Form tạo lịch học |
| `Create(Schedule schedule)` | POST | Admin, Teacher | Xử lý tạo lịch học |

---

## 📂 TuitionsController.cs
**Đường dẫn:** `Data/Controllers/TuitionsController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách học phí (Student: chỉ của mình) |
| `MyTuition()` | GET | Student | Học phí cá nhân (sắp xếp mới nhất) |
| `Details(int? id)` | GET | Authenticated | Chi tiết học phí (Student: chỉ của mình) |
| `Create()` | GET | Admin | Form tạo hóa đơn học phí |
| `Create(Tuition tuition)` | POST | Admin | Xử lý tạo hóa đơn |
| `Edit(int? id)` | GET | Admin | Form sửa hóa đơn |
| `Edit(int id, Tuition tuition)` | POST | Admin | Xử lý cập nhật hóa đơn |
| `Delete(int? id)` | GET | Admin | Xác nhận xóa hóa đơn |
| `DeleteConfirmed(int id)` | POST | Admin | Xử lý xóa hóa đơn |
| `Pay(int id)` | POST | Student, Admin | Thanh toán học phí (set Paid=true, PaymentDate=now) |

### Private Methods:
| Function | Mô tả |
|----------|-------|
| `TuitionExists(int id)` | Kiểm tra học phí có tồn tại |

---

## 📂 OnlineServicesController.cs
**Đường dẫn:** `Data/Controllers/OnlineServicesController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách yêu cầu dịch vụ (Student: chỉ của mình) |
| `Create()` | GET | Student | Form tạo yêu cầu dịch vụ |
| `Create(OnlineService onlineService)` | POST | Student | Xử lý tạo yêu cầu (auto set Status="Pending") |

---

## 📂 FeedbacksController.cs
**Đường dẫn:** `Data/Controllers/FeedbacksController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Authenticated | Danh sách feedback (Admin: tất cả, User: của mình) |
| `Create()` | GET | Authenticated | Form gửi feedback |
| `Create(Feedback feedback)` | POST | Authenticated | Xử lý gửi feedback (auto set UserId, DateCreated) |

---

## 📂 UsersController.cs
**Đường dẫn:** `Data/Controllers/UsersController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Admin | Danh sách người dùng |
| `Details(int? id)` | GET | Authenticated | Chi tiết người dùng |
| `Create()` | GET | Admin | Form tạo user |
| `Create(User user)` | POST | Admin | Xử lý tạo user (hash password, tạo Student/Teacher) |
| `Edit(int? id)` | GET | Admin | Form sửa user |
| `Edit(int id, User user)` | POST | Admin | Xử lý cập nhật user |
| `Delete(int? id)` | GET | Admin | Xác nhận xóa user |
| `DeleteConfirmed(int id)` | POST | Admin | Xử lý xóa user (cascade delete Student/Teacher) |

### Private Methods:
| Function | Mô tả |
|----------|-------|
| `UserExists(int id)` | Kiểm tra user có tồn tại |
| `HashPassword(string password)` | Mã hóa password bằng SHA256 |

---

## 📂 HomeController.cs
**Đường dẫn:** `Data/Controllers/HomeController.cs`

### Public Methods:
| Function | HTTP Method | Phân quyền | Mô tả |
|----------|-------------|------------|-------|
| `Index()` | GET | Anonymous | Trang chủ |
| `Privacy()` | GET | Anonymous | Trang chính sách |
| `Error()` | GET | Anonymous | Trang lỗi |

---

## 📊 TỔNG KẾT

### Tổng số Controllers: 13
1. AuthController
2. DashboardController
3. StudentsController
4. TeachersController
5. CoursesController
6. EnrollmentsController
7. GradesController
8. SchedulesController
9. TuitionsController
10. OnlineServicesController
11. FeedbacksController
12. UsersController
13. HomeController

### Tổng số Functions: ~80+ functions

### Phân loại theo HTTP Method:
- **GET:** ~45 functions (hiển thị views, forms)
- **POST:** ~35 functions (xử lý dữ liệu)

### Phân loại theo Phân quyền:
- **Admin only:** ~25 functions (CRUD operations)
- **Admin + Teacher:** ~8 functions (Grades, Schedules)
- **Student only:** ~10 functions (MyGrades, MySchedule, MyTuition, etc.)
- **Authenticated:** ~20 functions (Index, Details)
- **Anonymous:** ~5 functions (Login, Register, Home)

---

**Ghi chú:**
- Tất cả POST methods đều có `[ValidateAntiForgeryToken]` để bảo vệ CSRF
- Các functions có phân quyền đều dùng `[Authorize(Roles = "...")]`
- Student chỉ thao tác trên dữ liệu của mình (kiểm tra ownership)
- Admin có quyền cao nhất, quản lý toàn bộ hệ thống
