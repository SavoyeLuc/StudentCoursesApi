# Student Courses API

A C# Web API project that provides endpoints to manage students and courses.

## Features

- **Swagger UI**: Interactive API documentation available at the root URL when running in development mode
- **Student Management**: Get student information including first name, last name, and age
- **Course Management**: Get course information including course name, course number, and classroom location

## API Endpoints

### Students
- `GET /api/students` - Get all students
- `GET /api/students/{id}` - Get a specific student by ID

### Courses
- `GET /api/courses` - Get all courses
- `GET /api/courses/{id}` - Get a specific course by ID
- `GET /api/courses/number/{courseNumber}` - Get a course by course number (e.g., CS316)

## Sample Data

### Students
- John Doe (Age: 20)
- Jane Smith (Age: 22)
- Mike Johnson (Age: 19)

### Courses
- CS101: Introduction to Computer Science (Room A101)
- CS201: Data Structures and Algorithms (Room B205)
- CS316: Software Engineering (Room C301)
- CS350: Database Systems (Room D150)

## Running the Application

1. Navigate to the project directory:
   ```bash
   cd StudentCoursesApi
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Open your browser and navigate to `https://localhost:7XXX` (the port will be displayed in the terminal) to access the Swagger UI.

## Technologies Used

- .NET 8
- ASP.NET Core Web API
- Swagger/OpenAPI
- In-memory data storage
