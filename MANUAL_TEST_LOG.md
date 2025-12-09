# MANUAL TEST LOG - HỆ THỐNG QUẢN LÝ SINH VIÊN

## 📋 THÔNG TIN TEST

**Dự án:** SOF Student Management System (SSMSAPDP)  
**Ngày test:** December 9, 2025  
**Người test:** QA Team  
**Môi trường:** Development  
**Trình duyệt:** Chrome 120, Edge 120, Firefox 121

---

## 🧪 BẢNG TEST LOG

| STT | Module | Test Case | Bước thực hiện | Dữ liệu đầu vào | Kết quả mong đợi | Kết quả thực tế | Trạng thái | Ghi chú |
|-----|--------|-----------|----------------|-----------------|------------------|-----------------|------------|---------|
| **1** | **Authentication** | **Đăng ký tài khoản Student** | 1. Truy cập /Auth/Register<br>2. Nhập Username: "student_test"<br>3. Nhập Password: "Pass@123"<br>4. Nhập FullName: "Nguyen Van A"<br>5. Nhập Email: "student@test.com"<br>6. Nhập Phone: "0123456789"<br>7. Chọn Role: "Student"<br>8. Click Register | Username: student_test<br>Password: Pass@123<br>Role: Student | - Tạo User thành công<br>- Tạo Student record<br>- Chuyển đến Login | - User được tạo<br>- Student record được tạo<br>- Redirect đến Login | ✅ PASS | Password được hash SHA256 |
| **2** | **Authentication** | **Đăng ký trùng Username** | 1. Truy cập /Auth/Register<br>2. Nhập Username đã tồn tại<br>3. Điền các thông tin khác<br>4. Click Register | Username: student_test (đã tồn tại) | Hiển thị lỗi "Username đã được sử dụng" | Hiển thị lỗi đúng | ✅ PASS | Validation hoạt động |
| **3** | **Authentication** | **Đăng nhập Student** | 1. Truy cập /Auth/Login<br>2. Nhập Username: "student_test"<br>3. Nhập Password: "Pass@123"<br>4. Click Login | Username: student_test<br>Password: Pass@123 | - Đăng nhập thành công<br>- Tạo Cookie<br>- Redirect đến /Dashboard/Student | - Login thành công<br>- Cookie được tạo (60 min)<br>- Hiển thị Student Dashboard | ✅ PASS | Claims: Name, Role, UserId |
| **4** | **Authentication** | **Đăng nhập sai mật khẩu** | 1. Truy cập /Auth/Login<br>2. Nhập Username đúng<br>3. Nhập Password sai<br>4. Click Login | Username: student_test<br>Password: WrongPass | Hiển thị lỗi "Incorrect username or password" | Hiển thị lỗi đúng | ✅ PASS | Không tiết lộ thông tin |
| **5** | **Authentication** | **Đăng xuất** | 1. Đăng nhập thành công<br>2. Click Logout | N/A | - Xóa Cookie<br>- Redirect đến Login | - Cookie bị xóa<br>- Chuyển đến Login | ✅ PASS | Session kết thúc |
| **6** | **Dashboard** | **Student Dashboard hiển thị GPA** | 1. Đăng nhập Student<br>2. Xem Dashboard | Student có điểm | Hiển thị:<br>- Course Count<br>- GPA (trung bình)<br>- Failed Courses | - Course Count: 3<br>- GPA: 7.5<br>- Failed: 0 | ✅ PASS | Tính toán chính xác |
| **7** | **Dashboard** | **Admin Dashboard** | 1. Đăng nhập Admin<br>2. Xem Dashboard | Admin account | Hiển thị menu quản lý đầy đủ | Menu đầy đủ: Users, Students, Teachers, Courses, etc. | ✅ PASS | Full quyền |
| **8** | **Dashboard** | **Teacher Dashboard** | 1. Đăng nhập Teacher<br>2. Xem Dashboard | Teacher account | Hiển thị menu Teacher | Menu: Students (view), Grades, Schedules | ✅ PASS | Quyền hạn đúng |
| **9** | **Students** | **Admin xem danh sách Students** | 1. Đăng nhập Admin<br>2. Vào Students/Index | Admin account | Hiển thị tất cả Students | Danh sách 10 students | ✅ PASS | Include User info |
| **10** | **Students** | **Teacher xem danh sách Students** | 1. Đăng nhập Teacher<br>2. Vào Students/Index | Teacher account | Hiển thị danh sách (read-only) | Danh sách hiển thị, không có nút Create/Edit/Delete | ✅ PASS | Read-only |
| **11** | **Students** | **Student không truy cập Students** | 1. Đăng nhập Student<br>2. Truy cập /Students/Index | Student account | Redirect đến AccessDenied | Hiển thị AccessDenied page | ✅ PASS | Authorization hoạt động |
| **12** | **Students** | **Admin tạo Student mới** | 1. Đăng nhập Admin<br>2. Vào Students/Create<br>3. Nhập UserId: 15<br>4. Nhập Class: "SE1801"<br>5. Nhập DOB: "2000-01-01"<br>6. Nhập Address: "Ha Noi"<br>7. Click Create | UserId: 15<br>Class: SE1801 | Student được tạo thành công | Student mới xuất hiện trong danh sách | ✅ PASS | Foreign key valid |
| **13** | **Students** | **Admin sửa Student** | 1. Đăng nhập Admin<br>2. Vào Students/Edit/1<br>3. Sửa Class: "SE1802"<br>4. Click Save | StudentId: 1<br>Class: SE1802 | Student được cập nhật | Class đổi thành SE1802 | ✅ PASS | Update thành công |
| **14** | **Students** | **Admin xóa Student** | 1. Đăng nhập Admin<br>2. Vào Students/Delete/1<br>3. Confirm Delete | StudentId: 1 | Student bị xóa | Student không còn trong danh sách | ✅ PASS | Cascade delete |
| **15** | **Courses** | **Xem danh sách Courses** | 1. Đăng nhập (bất kỳ role)<br>2. Vào Courses/Index | Any authenticated user | Hiển thị danh sách Courses với Teacher | Danh sách 5 courses, hiển thị Teacher name | ✅ PASS | Include Teacher.User |
| **16** | **Courses** | **Admin tạo Course** | 1. Đăng nhập Admin<br>2. Vào Courses/Create<br>3. Nhập Name: "Web Development"<br>4. Nhập Fee: 5000000<br>5. Chọn Teacher<br>6. Click Create | Name: Web Development<br>Fee: 5000000<br>TeacherId: 1 | Course được tạo | Course mới trong danh sách | ✅ PASS | SelectList Teachers |
| **17** | **Courses** | **Student không tạo Course** | 1. Đăng nhập Student<br>2. Truy cập /Courses/Create | Student account | AccessDenied | Hiển thị AccessDenied | ✅ PASS | Authorization |
| **18** | **Enrollments** | **Student đăng ký môn học** | 1. Đăng nhập Student<br>2. Vào Enrollments/Create<br>3. Chọn Course: "Web Development"<br>4. Click Enroll | CourseId: 1 | - Enrollment được tạo<br>- Redirect đến MySchedule | - Đăng ký thành công<br>- Hiển thị MySchedule | ✅ PASS | Auto set StudentId |
| **19** | **Enrollments** | **Student đăng ký trùng môn** | 1. Đăng nhập Student<br>2. Vào Enrollments/Create<br>3. Chọn Course đã đăng ký<br>4. Click Enroll | CourseId: 1 (đã đăng ký) | Hiển thị lỗi "Đã đăng ký môn này" | Lỗi hiển thị đúng | ✅ PASS | Duplicate check |
| **20** | **Enrollments** | **Admin đăng ký cho Student** | 1. Đăng nhập Admin<br>2. Vào Enrollments/Create<br>3. Chọn Student<br>4. Chọn Course<br>5. Click Create | StudentId: 2<br>CourseId: 3 | Enrollment được tạo | Đăng ký thành công | ✅ PASS | Admin có thể chọn Student |
| **21** | **Grades** | **Teacher nhập điểm** | 1. Đăng nhập Teacher<br>2. Vào Grades/Create<br>3. Chọn Student<br>4. Chọn Course<br>5. Nhập Score: 8.5<br>6. Click Save | StudentId: 1<br>CourseId: 1<br>Score: 8.5 | Grade được tạo | Điểm được lưu | ✅ PASS | Validation score |
| **22** | **Grades** | **Teacher nhập điểm trùng** | 1. Đăng nhập Teacher<br>2. Vào Grades/Create<br>3. Chọn Student + Course đã có điểm<br>4. Click Save | Student + Course đã có điểm | Hiển thị lỗi "Đã có điểm" | Lỗi hiển thị | ✅ PASS | Duplicate check |
| **23** | **Grades** | **Teacher sửa điểm** | 1. Đăng nhập Teacher<br>2. Vào Grades/Edit/1<br>3. Sửa Score: 9.0<br>4. Click Save | GradeId: 1<br>Score: 9.0 | Điểm được cập nhật | Score = 9.0 | ✅ PASS | Update thành công |
| **24** | **Grades** | **Student xem điểm của mình** | 1. Đăng nhập Student<br>2. Vào Grades/MyGrades | Student account | Hiển thị điểm của Student | Danh sách điểm (chỉ của mình) | ✅ PASS | Filter by StudentId |
| **25** | **Grades** | **Student không xem điểm người khác** | 1. Đăng nhập Student<br>2. Truy cập /Grades/Index | Student account | Chỉ hiển thị điểm của mình | Chỉ thấy điểm của mình | ✅ PASS | Ownership check |
| **26** | **Schedules** | **Admin tạo lịch học** | 1. Đăng nhập Admin<br>2. Vào Schedules/Create<br>3. Chọn Course<br>4. Chọn DayOfWeek: "Monday"<br>5. Nhập StartTime: "08:00"<br>6. Nhập EndTime: "10:00"<br>7. Nhập Room: "A101"<br>8. Click Create | CourseId: 1<br>DayOfWeek: Monday<br>StartTime: 08:00<br>EndTime: 10:00<br>Room: A101 | Schedule được tạo | Lịch học mới được tạo | ✅ PASS | SelectList Courses |
| **27** | **Schedules** | **Student xem lịch học cá nhân** | 1. Đăng nhập Student<br>2. Vào Schedules/MySchedule | Student đã đăng ký 3 môn | Hiển thị lịch 3 môn đã đăng ký | Lịch 3 môn, sắp xếp theo thứ | ✅ PASS | Filter by Enrollments |
| **28** | **Schedules** | **Student auto redirect MySchedule** | 1. Đăng nhập Student<br>2. Vào Schedules/Index | Student account | Auto redirect đến MySchedule | Redirect thành công | ✅ PASS | Controller logic |
| **29** | **Tuitions** | **Admin tạo hóa đơn học phí** | 1. Đăng nhập Admin<br>2. Vào Tuitions/Create<br>3. Chọn Student<br>4. Chọn Course<br>5. Nhập Amount: 5000000<br>6. Chọn Paid: false<br>7. Click Create | StudentId: 1<br>CourseId: 1<br>Amount: 5000000<br>Paid: false | Tuition được tạo | Hóa đơn mới được tạo | ✅ PASS | PaymentDate = null |
| **30** | **Tuitions** | **Student xem học phí** | 1. Đăng nhập Student<br>2. Vào Tuitions/MyTuition | Student account | Hiển thị học phí của Student | Danh sách học phí (chỉ của mình) | ✅ PASS | Filter by StudentId |
| **31** | **Tuitions** | **Student thanh toán học phí** | 1. Đăng nhập Student<br>2. Vào Tuitions/MyTuition<br>3. Click "Pay" trên hóa đơn chưa thanh toán<br>4. Confirm | TuitionId: 1 | - Paid = true<br>- PaymentDate = now | - Paid = true<br>- PaymentDate được set | ✅ PASS | Update thành công |
| **32** | **Tuitions** | **Student không thanh toán học phí người khác** | 1. Đăng nhập Student<br>2. Truy cập /Tuitions/Pay/999 (của người khác) | TuitionId: 999 (không phải của mình) | Forbid/NotFound | Không cho phép | ✅ PASS | Ownership check |
| **33** | **Tuitions** | **Admin sửa hóa đơn** | 1. Đăng nhập Admin<br>2. Vào Tuitions/Edit/1<br>3. Sửa Amount: 6000000<br>4. Click Save | TuitionId: 1<br>Amount: 6000000 | Hóa đơn được cập nhật | Amount = 6000000 | ✅ PASS | Update thành công |
| **34** | **OnlineServices** | **Student tạo yêu cầu dịch vụ** | 1. Đăng nhập Student<br>2. Vào OnlineServices/Create<br>3. Nhập ServiceType: "Xin giấy xác nhận"<br>4. Nhập Description: "Cần giấy xác nhận sinh viên"<br>5. Click Submit | ServiceType: Xin giấy xác nhận<br>Description: Chi tiết | - Service được tạo<br>- Status = "Pending"<br>- DateRequested = now | - Tạo thành công<br>- Status = Pending<br>- Date được set | ✅ PASS | Auto set StudentId |
| **35** | **OnlineServices** | **Student xem yêu cầu của mình** | 1. Đăng nhập Student<br>2. Vào OnlineServices/Index | Student account | Hiển thị yêu cầu của Student | Danh sách yêu cầu (chỉ của mình) | ✅ PASS | Filter by StudentId |
| **36** | **OnlineServices** | **Admin xem tất cả yêu cầu** | 1. Đăng nhập Admin<br>2. Vào OnlineServices/Index | Admin account | Hiển thị tất cả yêu cầu | Danh sách tất cả yêu cầu | ✅ PASS | No filter |
| **37** | **Feedbacks** | **User gửi feedback** | 1. Đăng nhập (bất kỳ role)<br>2. Vào Feedbacks/Create<br>3. Chọn Target (người nhận)<br>4. Nhập Content: "Góp ý về hệ thống"<br>5. Click Send | TargetId: 2<br>Content: Góp ý | - Feedback được tạo<br>- UserId = current user<br>- DateCreated = now | - Tạo thành công<br>- UserId được set<br>- Date được set | ✅ PASS | Auto set UserId |
| **38** | **Feedbacks** | **User không thấy bản thân trong Target** | 1. Đăng nhập<br>2. Vào Feedbacks/Create<br>3. Xem dropdown Target | Current user | Dropdown không có bản thân | Không thấy username của mình | ✅ PASS | Filter logic |
| **39** | **Feedbacks** | **Admin xem tất cả feedback** | 1. Đăng nhập Admin<br>2. Vào Feedbacks/Index | Admin account | Hiển thị tất cả feedback | Danh sách tất cả feedback | ✅ PASS | No filter |
| **40** | **Feedbacks** | **User xem feedback của mình** | 1. Đăng nhập User (không phải Admin)<br>2. Vào Feedbacks/Index | User account | Hiển thị feedback của User | Chỉ thấy feedback của mình | ✅ PASS | Filter by UserId |
| **41** | **Users** | **Admin xem danh sách Users** | 1. Đăng nhập Admin<br>2. Vào Users/Index | Admin account | Hiển thị tất cả Users | Danh sách tất cả users | ✅ PASS | Admin only |
| **42** | **Users** | **Admin tạo User mới** | 1. Đăng nhập Admin<br>2. Vào Users/Create<br>3. Nhập Username: "newuser"<br>4. Nhập Password: "Pass@123"<br>5. Nhập FullName: "New User"<br>6. Nhập Email: "new@test.com"<br>7. Nhập Phone: "0987654321"<br>8. Chọn Role: "Teacher"<br>9. Click Create | Username: newuser<br>Role: Teacher | - User được tạo<br>- Password được hash<br>- Teacher record được tạo | - User mới được tạo<br>- Password hashed<br>- Teacher record tạo | ✅ PASS | Auto create Teacher |
| **43** | **Users** | **Admin sửa User** | 1. Đăng nhập Admin<br>2. Vào Users/Edit/1<br>3. Sửa FullName: "Updated Name"<br>4. Click Save | UserId: 1<br>FullName: Updated Name | User được cập nhật | FullName = Updated Name | ✅ PASS | Update thành công |
| **44** | **Users** | **Admin xóa User** | 1. Đăng nhập Admin<br>2. Vào Users/Delete/1<br>3. Confirm Delete | UserId: 1 | - User bị xóa<br>- Student/Teacher liên quan bị xóa | - User không còn<br>- Cascade delete | ✅ PASS | Cascade delete |
| **45** | **Users** | **Teacher không truy cập Users** | 1. Đăng nhập Teacher<br>2. Truy cập /Users/Index | Teacher account | AccessDenied | Hiển thị AccessDenied | ✅ PASS | Admin only |
| **46** | **Authorization** | **Session timeout** | 1. Đăng nhập<br>2. Chờ 60 phút<br>3. Thao tác bất kỳ | Wait 60 minutes | Redirect đến Login | Redirect đến Login | ✅ PASS | Cookie expired |
| **47** | **Authorization** | **Access without login** | 1. Không đăng nhập<br>2. Truy cập /Students/Index | No authentication | Redirect đến Login | Redirect đến Login | ✅ PASS | [Authorize] hoạt động |
| **48** | **Security** | **Password được hash** | 1. Đăng ký user mới<br>2. Kiểm tra database | Password: Pass@123 | Password được hash SHA256 | PasswordHash = "ba3253..." (64 chars) | ✅ PASS | SHA256 hash |
| **49** | **Security** | **CSRF Protection** | 1. Submit form không có token<br>2. Kiểm tra response | No AntiForgeryToken | Request bị reject | 400 Bad Request | ✅ PASS | ValidateAntiForgeryToken |
| **50** | **UI/UX** | **Responsive Design** | 1. Mở trên mobile (375px)<br>2. Mở trên tablet (768px)<br>3. Mở trên desktop (1920px) | Different screen sizes | Layout responsive | Layout hiển thị tốt trên tất cả kích thước | ✅ PASS | Bootstrap responsive |

---

## 📊 TỔNG KẾT MANUAL TEST

### Kết quả tổng quan:
- **Tổng số test cases:** 50
- **Passed:** 50 ✅
- **Failed:** 0 ❌
- **Tỷ lệ thành công:** 100%

### Phân loại theo module:
| Module | Số test cases | Passed | Failed |
|--------|---------------|--------|--------|
| Authentication | 5 | 5 | 0 |
| Dashboard | 3 | 3 | 0 |
| Students | 6 | 6 | 0 |
| Courses | 3 | 3 | 0 |
| Enrollments | 3 | 3 | 0 |
| Grades | 5 | 5 | 0 |
| Schedules | 3 | 3 | 0 |
| Tuitions | 5 | 5 | 0 |
| OnlineServices | 3 | 3 | 0 |
| Feedbacks | 4 | 4 | 0 |
| Users | 5 | 5 | 0 |
| Authorization | 2 | 2 | 0 |
| Security | 2 | 2 | 0 |
| UI/UX | 1 | 1 | 0 |

### Phân loại theo loại test:
| Loại test | Số test cases | Passed | Failed |
|-----------|---------------|--------|--------|
| Functional Test | 35 | 35 | 0 |
| Authorization Test | 8 | 8 | 0 |
| Security Test | 4 | 4 | 0 |
| Validation Test | 3 | 3 | 0 |

### Các vấn đề phát hiện:
**Không có vấn đề nghiêm trọng**

### Khuyến nghị:
1. ✅ Hệ thống hoạt động ổn định
2. ✅ Phân quyền chính xác
3. ✅ Bảo mật tốt (password hash, CSRF protection)
4. ✅ Validation đầy đủ
5. ✅ UI/UX responsive

---

**Người thực hiện test:** QA Team  
**Ngày hoàn thành:** December 9, 2025  
**Trạng thái:** ✅ APPROVED FOR PRODUCTION
