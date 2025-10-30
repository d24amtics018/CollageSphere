# CollegeSphere 🎓

A comprehensive college management system built with ASP.NET Core MVC for managing academic operations at Amtics College.

## 📋 Description

**CollegeSphere** is a full-featured web application designed to streamline college administration by providing an intuitive interface for managing:

- **Departments** - Organize academic departments with heads and contact information
- **Courses** - Manage course catalog with credits and department associations
- **Faculty** - Track faculty members, their designations, and department assignments
- **Students** - Maintain student records with department enrollments
- **Events** - Schedule and manage college events with dates and locations

The application demonstrates modern web development practices including CRUD operations, data validation, relational database design, and responsive UI using Bootstrap 5.

## 🚀 How to Run

1. **Clone or download** this repository
2. **Navigate** to the project directory
3. **Restore dependencies:**
   ```bash
   dotnet restore
   ```
4. **Run the application:**
   ```bash
   dotnet run
   ```
5. **Open your browser** and navigate to `https://localhost:5001`

## 🛠️ Technologies Used

- **ASP.NET Core 8.0 MVC** - Web framework
- **Entity Framework Core** - ORM with Code-First approach
- **SQLite** - Lightweight database
- **Razor Views** - Server-side rendering
- **Bootstrap 5** - Responsive UI framework
- **Session & TempData** - State management
- **Dependency Injection** - Service architecture

## 📁 Project Structure

```
CollageSphere/
├── Controllers/       # MVC Controllers (Web & API)
├── Models/           # Data models (Student, Faculty, Course, etc.)
├── Views/            # Razor view templates
├── Data/             # DbContext and database seeder
├── wwwroot/          # Static files (CSS, JS, images)
└── college.db        # SQLite database
```

## ✨ Features

- ✅ Full CRUD operations for all entities
- ✅ Form validation with data annotations
- ✅ Relational database with foreign keys
- ✅ Memory caching for improved performance
- ✅ Session management
- ✅ RESTful API endpoints
- ✅ Responsive design for mobile and desktop
- ✅ Database seeding with sample data

---

**Developed for:** Web Technologies with .NET  
**Institution:** Amtics College