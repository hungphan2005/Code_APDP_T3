# KIẾN TRÚC HỆ THỐNG & LUỒNG HOẠT ĐỘNG

## 🏗️ KIẾN TRÚC TỔNG QUAN

### Mô hình: ASP.NET Core MVC

```
┌─────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                    │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐              │
│  │  Views   │  │  Layout  │  │  Shared  │              │
│  │ (.cshtml)│  │  Navbar  │  │Components│              │
│  └──────────┘  └──────────┘  └──────────┘              │
└─────────────────────────────────────────────────────────┘
                         ↕
┌─────────────────────────────────────────────────────────┐
│                   APPLICATION LAYER                      │
│  ┌──────────────────────────────────────────────────┐  │
│  │              Controllers (13)                     │  │
│  │  Auth | Dashboard | Students | Teachers | ...    │  │
│  └──────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────┐  │
│  │              ViewModels                           │  │
│  │  LoginVM | RegisterVM | ...                       │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                         ↕
┌─────────────────────────────────────────────────────────┐
│                    BUSINESS LAYER                        │
│  ┌──────────────────────────────────────────────────┐  │
│  │              Models (10)                          │  │
│  │  User | Student | Teacher | Course | ...         │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                         ↕
┌─────────────────────────────────────────────────────────┐
│                     DATA LAYER                           │
│  ┌──────────────────────────────────────────────────┐  │
│  │         SSMSAPDPContext (DbContext)               │  │
│  │  - DbSet<User>                                    │  │
│  │  - DbSet<Student>                                 │  │
│  │  - DbSet<Teacher>                                 │  │
│  │  - DbSet<Course>                                  │  │
│  │  - ...                                            │  │
│  └──────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────┐  │
│  │         DbInitializer (Seed Data)                 │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                         ↕
┌─────────────────────────────────────────────────────────┐
│                   DATABASE LAYER                         │
│              SQL Server Database                         │
│  Tables: User, Student, Teacher, Course,                │
│          Enrollment, Grade, Schedule, Tuition, ...      │
└─────────────────────────────────────────────────────────┘
```

---

## 🔐 HỆ THỐNG XÁC THỰC & PHÂN QUYỀN

### Authentication Flow

```
┌──────────┐
│  User    │
└────┬─────┘
     │ 1. Truy cập /Auth/Login
     ↓
┌────────────────────┐
│  AuthController    │
│  - Login() GET     │
└────┬───────────────┘
     │ 2. Hiển thị form
     ↓
┌────────────────────┐
│  Login View        │
│  - Username        │
│  - Password        │
└────┬───────────────┘
     │ 3. Submit form
     ↓
┌────────────────────┐
│  AuthController    │
│  - Login() POST    │
└────┬───────────────┘
     │ 4. Validate credentials
     ↓
┌────────────────────┐
│  Database          │
│  - Check User      │
│  - Verify Password │
└────┬───────────────┘
     │ 5. If valid
     ↓
┌────────────────────┐
│  Create Claims     │
│  - Name            │
│  - Role            │
│  - UserId          │
│  - FullName        │
└────┬───────────────┘
     │ 6. Sign In
     ↓
┌────────────────────┐
│  Cookie Auth       │
│  - Set Cookie      │
│  - Expire: 60 min  │
└────┬───────────────┘
     │ 7. Redirect by Role
     ↓
┌────────────────────┐
│  Dashboard         │
│  - Admin           │
│  - Teacher         │
│  - Student         │
└────────────────────┘
```

### Authorization Flow

```
User Request → [Authorize] Attribute → Check Authentication
                                              ↓
                                         Authenticated?
                                         ↙         ↘
                                      YES          NO
                                       ↓            ↓
                              Check Role      Redirect to
                              Required?       /Auth/Login
                              ↙      ↘
                           YES       NO
                            ↓         ↓
                    Has Required   Allow
                       Role?      Access
                      ↙    ↘
                   YES     NO
                    ↓       ↓
                 Allow   Redirect to
                Access   /Auth/AccessDenied
```

---

## 📊 LUỒNG DỮ LIỆU CHÍNH

### 1. Đăng ký môn học (Student)

```
Student Dashboard
       ↓
View Courses (Courses/Index)
       ↓
Select Course
       ↓
Enrollments/Create
       ↓
Submit Form
       ↓
EnrollmentsController.Create()
       ↓
Validate:
- Check duplicate enrollment
- Get StudentId from logged-in user
       ↓
Save to Database (Enrollment table)
       ↓
Redirect to MySchedule
       ↓
Display enrolled courses schedule
```

### 2. Nhập điểm (Teacher/Admin)

```
Teacher/Admin Dashboard
       ↓
Grades/Create
       ↓
Select Student & Course
       ↓
Enter Score
       ↓
Submit Form
       ↓
GradesController.Create()
       ↓
Validate:
- Check duplicate (1 student, 1 course = 1 grade)
- Validate score range
       ↓
Save to Database (Grade table)
       ↓
Redirect to Grades/Index
       ↓
Display all grades
```

### 3. Xem điểm & GPA (Student)

```
Student Dashboard
       ↓
Calculate GPA:
- Get all grades for student
- Average(scores)
- Count failed courses (score < 5)
       ↓
Display on Dashboard:
- Course Count
- GPA
- Failed Courses
       ↓
Click "My Grades"
       ↓
Grades/MyGrades
       ↓
Display detailed grades:
- Course Name
- Score
- Sorted by newest
```

### 4. Thanh toán học phí (Student)

```
Student Dashboard
       ↓
Tuitions/MyTuition
       ↓
View unpaid tuitions
       ↓
Click "Pay" button
       ↓
TuitionsController.Pay()
       ↓
Validate:
- Check ownership (student's tuition)
- Check not already paid
       ↓
Update Database:
- Set Paid = true
- Set PaymentDate = DateTime.Now
       ↓
Redirect to MyTuition
       ↓
Display updated status
```

---

## 🗄️ CẤU TRÚC DATABASE

### Entity Relationship Diagram (ERD)

```
┌─────────────┐
│    User     │
│─────────────│
│ UserId (PK) │
│ Username    │
│ PasswordHash│
│ Role        │
│ FullName    │
│ Email       │
│ Phone       │
└──────┬──────┘
       │ 1
       │
       ├──────────────────┐
       │                  │
       │ 1                │ 1
       ↓                  ↓
┌─────────────┐    ┌─────────────┐
│   Student   │    │   Teacher   │
│─────────────│    │─────────────│
│StudentId(PK)│    │TeacherId(PK)│
│ UserId (FK) │    │ UserId (FK) │
│ Class       │    │ Department  │
│ DOB         │    └──────┬──────┘
│ Address     │           │ 1
└──────┬──────┘           │
       │ 1                │
       │                  ↓ *
       │           ┌─────────────┐
       │           │   Course    │
       │           │─────────────│
       │           │CourseId (PK)│
       │           │ Name        │
       │           │ Fee         │
       │           │ Schedule    │
       │           │TeacherId(FK)│
       │           └──────┬──────┘
       │                  │ 1
       │                  │
       ├──────────────────┼──────────────────┐
       │ *                │ *                │ *
       ↓                  ↓                  ↓
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│ Enrollment  │    │    Grade    │    │  Schedule   │
│─────────────│    │─────────────│    │─────────────│
│EnrollmentId │    │  GradeId    │    │ ScheduleId  │
│StudentId(FK)│    │StudentId(FK)│    │ CourseId(FK)│
│CourseId (FK)│    │CourseId (FK)│    │ DayOfWeek   │
│ EnrollDate  │    │   Score     │    │ StartTime   │
└─────────────┘    └─────────────┘    │ EndTime     │
                                       │   Room      │
       │ *                             └─────────────┘
       ↓
┌─────────────┐
│   Tuition   │
│─────────────│
│ TuitionId   │
│StudentId(FK)│
│CourseId (FK)│
│   Amount    │
│    Paid     │
│ PaymentDate │
└─────────────┘

┌─────────────┐
│OnlineService│
│─────────────│
│  ServiceId  │
│StudentId(FK)│
│ ServiceType │
│ Description │
│   Status    │
│DateRequested│
└─────────────┘

┌─────────────┐
│  Feedback   │
│─────────────│
│ FeedbackId  │
│ UserId (FK) │
│ TargetId(FK)│
│  Content    │
│ DateCreated │
└─────────────┘
```

### Relationships:
- **User → Student:** 1-to-1 (optional)
- **User → Teacher:** 1-to-1 (optional)
- **Teacher → Course:** 1-to-Many
- **Student → Enrollment:** 1-to-Many
- **Course → Enrollment:** 1-to-Many
- **Student → Grade:** 1-to-Many
- **Course → Grade:** 1-to-Many
- **Course → Schedule:** 1-to-Many
- **Student → Tuition:** 1-to-Many
- **Course → Tuition:** 1-to-Many
- **Student → OnlineService:** 1-to-Many
- **User → Feedback:** 1-to-Many (as sender)
- **User → Feedback:** 1-to-Many (as receiver)

---

## 🔄 VÒNG ĐỜI REQUEST

### Typical Request Flow

```
1. Browser Request
   ↓
2. ASP.NET Core Pipeline
   ↓
3. Routing Middleware
   ↓
4. Authentication Middleware
   - Check Cookie
   - Validate User
   ↓
5. Authorization Middleware
   - Check [Authorize] attribute
   - Validate Role
   ↓
6. Controller Action
   - Receive parameters
   - Validate ModelState
   ↓
7. Business Logic
   - Process data
   - Apply rules
   ↓
8. Data Access (DbContext)
   - Query database
   - Save changes
   ↓
9. Return View/Redirect
   - Pass data to View
   - Or redirect to another action
   ↓
10. Razor View Engine
    - Render HTML
    - Apply layout
    ↓
11. Response to Browser
    - HTML page
    - Or JSON data
```

---

## 🎨 GIAO DIỆN NGƯỜI DÙNG

### Layout Structure

```
┌─────────────────────────────────────────────────────┐
│                    NAVBAR                            │
│  Logo | Home | Menu Items | User Name | Logout      │
└─────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────┐
│                  BREADCRUMB                          │
│  Home > Module > Action                              │
└─────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────┐
│                                                      │
│                  MAIN CONTENT                        │
│                                                      │
│  ┌────────────────────────────────────────────┐    │
│  │         Page Title                          │    │
│  └────────────────────────────────────────────┘    │
│                                                      │
│  ┌────────────────────────────────────────────┐    │
│  │         Content Area                        │    │
│  │  - Tables                                   │    │
│  │  - Forms                                    │    │
│  │  - Cards                                    │    │
│  │  - Charts (Dashboard)                       │    │
│  └────────────────────────────────────────────┘    │
│                                                      │
└─────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────┐
│                    FOOTER                            │
│  © 2025 SSMSAPDP | Privacy | Terms                  │
└─────────────────────────────────────────────────────┘
```

### Menu Items by Role

**Admin Menu:**
```
- Dashboard
- Users
  - List Users
  - Create User
- Students
  - List Students
  - Create Student
- Teachers
  - List Teachers
  - Create Teacher
- Courses
  - List Courses
  - Create Course
- Enrollments
  - List Enrollments
  - Create Enrollment
- Grades
  - List Grades
  - Create Grade
- Schedules
  - List Schedules
  - Create Schedule
- Tuitions
  - List Tuitions
  - Create Tuition
- Online Services
  - View Requests
- Feedbacks
  - View All Feedbacks
```

**Teacher Menu:**
```
- Dashboard
- Students (View Only)
- Teachers (View Only)
- Courses (View Only)
- Grades
  - List Grades
  - Create Grade
  - Edit Grade
- Schedules
  - List Schedules
  - Create Schedule
- Feedbacks
  - My Feedbacks
  - Send Feedback
```

**Student Menu:**
```
- Dashboard
  - Course Count
  - GPA
  - Failed Courses
- Courses (View Only)
- Enrollments
  - My Enrollments
  - Enroll Course
- Grades
  - My Grades
- Schedules
  - My Schedule
- Tuitions
  - My Tuition
  - Pay Tuition
- Online Services
  - My Requests
  - Create Request
- Feedbacks
  - My Feedbacks
  - Send Feedback
```

---

## 🔧 CẤU HÌNH & KHỞI TẠO

### Program.cs Configuration

```csharp
1. Add DbContext
   - Connection String from appsettings.json
   - Use SQL Server

2. Add Authentication
   - Cookie Authentication
   - Login Path: /Auth/Login
   - Access Denied Path: /Auth/AccessDenied
   - Expire: 60 minutes

3. Add Controllers with Views
   - MVC Pattern

4. Seed Data (DbInitializer)
   - Create default Admin
   - Create sample Teachers
   - Create sample Students
   - Create sample Courses

5. Configure Middleware Pipeline
   - Exception Handler
   - HTTPS Redirection
   - Static Files
   - Routing
   - Authentication
   - Authorization
   - Endpoints
```

### Seed Data (DbInitializer)

```
On First Run:
1. Check if Users exist
2. If not, create:
   - Admin user (admin/admin123)
   - Teacher users (teacher1/pass123, teacher2/pass123)
   - Student users (student1/pass123, student2/pass123)
3. Create corresponding Teacher/Student records
4. Create sample Courses
5. Create sample Enrollments
6. Create sample Grades
7. Create sample Schedules
```

---

## 📈 PERFORMANCE & OPTIMIZATION

### Database Optimization
- **Indexes:** Primary Keys, Foreign Keys
- **Eager Loading:** Include() for related entities
- **Lazy Loading:** Disabled (explicit loading)
- **Query Optimization:** Select only needed columns

### Caching Strategy
- **Session Cache:** User authentication (Cookie)
- **ViewBag/ViewData:** Temporary data for views
- **TempData:** Data between redirects

### Security Measures
- **Password Hashing:** SHA256
- **Anti-CSRF:** ValidateAntiForgeryToken
- **SQL Injection:** Parameterized queries (EF Core)
- **XSS Protection:** Razor encoding
- **Authorization:** Role-based access control

---

## 🚀 DEPLOYMENT

### Requirements
- .NET 6.0 or higher
- SQL Server 2019 or higher
- IIS or Kestrel web server

### Steps
1. Update Connection String in appsettings.json
2. Run Migrations: `dotnet ef database update`
3. Build: `dotnet build --configuration Release`
4. Publish: `dotnet publish --configuration Release`
5. Deploy to server
6. Configure IIS/Kestrel
7. Test application

---

## 📝 MAINTENANCE

### Regular Tasks
- Backup database daily
- Monitor error logs
- Update dependencies
- Review user feedback
- Optimize slow queries
- Clean up old data

### Troubleshooting
- Check logs in `/logs` folder
- Verify database connection
- Check user permissions
- Review error messages
- Test in development environment

---

**Tài liệu này mô tả kiến trúc và luồng hoạt động của hệ thống SSMSAPDP.**
