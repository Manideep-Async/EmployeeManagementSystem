# Employee Management System

This project is a simple Employee Management System developed using ASP.NET Core Web API for the backend and React with TypeScript for the frontend.  
The purpose of this application is to manage employees, departments and attendance records within an organization.

The system also provides features like authentication using JWT, report generation in Excel and PDF format, and dashboard analytics.

This project was built as part of a technical assignment to demonstrate backend development skills, API design and integration with a frontend application.

---

## Technologies Used

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- MySQL Database
- JWT Authentication
- Swagger for API documentation

### Frontend
- React
- TypeScript
- Axios
- React Router

### Additional Libraries
- EPPlus for Excel report generation
- iText7 for PDF report generation
- FluentValidation for API request validation

---

## Project Architecture

The backend follows a layered architecture to keep the code organized and maintainable.

### EmployeeManagement.API
Contains controllers, middleware, API configuration and authentication setup.

### EmployeeManagement.Core
Contains entities, DTOs and interfaces used across the application.

### EmployeeManagement.Infrastructure
Contains database context, repository implementations and service logic.

This structure helps separate business logic, data access and API layers.

---

## Features Implemented

### Authentication
- User registration
- User login with JWT authentication
- Secure API endpoints using authorization

### Employee Management
- Create employee
- Update employee
- Delete employee
- View employee list
- Get employee details

### Department Management
- Create department
- Update department
- Delete department
- View department list

### Attendance Management
- Mark employee attendance
- View attendance records
- View attendance by employee

### Reports
The system supports exporting reports in both Excel and PDF format.

- Employee report (Excel)
- Employee report (PDF)
- Attendance report (Excel)
- Attendance report (PDF)

---

## Additional Modules

The database also includes support for the following modules:

- Leave Requests
- Salary Payments
- Audit Logs

Basic APIs are available for these modules to support HR related operations.

---

## Bonus Features

Some additional features were implemented to enhance the project functionality.

### Dashboard Analytics
Additional endpoints were created to provide insights such as:

- Total number of employees
- Total departments
- Employee count by department
- Monthly hiring trends
- Attendance summary

### Validation
FluentValidation was integrated to validate incoming API requests and ensure proper input data.

### Exception Handling
A global exception middleware is used to handle errors and return consistent responses.

---

## API Documentation

Swagger has been integrated for testing and documenting the API endpoints.

After running the backend project, Swagger can be accessed at:


https://localhost:5001/swagger



Swagger allows testing all APIs directly from the browser.

---

## Database

The system uses MySQL as the database.

Main tables used in this project:

- roles
- users
- departments
- employees
- attendance
- leave_requests
- salary_payments
- audit_logs

The database includes proper relationships between employees, departments and attendance records.

---

## How to Run the Backend

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Update the database connection string in `appsettings.json`.
4. Create the database using the provided SQL script.
5. Run the API project.

Swagger will open automatically after the application starts.

---

## How to Run the Frontend

Navigate to the frontend folder:
employee-management-ui


Install dependencies:


npm install


Run the application:


npm run dev


The frontend will run at:


http://localhost:5173


Make sure the backend API is running before starting the frontend.

---

## Project Structure


EmployeeManagementSystem@Manideep
│
├── EmployeeManagement.API
│
├── EmployeeManagement.Core
│
├── EmployeeManagement.Infrastructure
│
├── employee-management-ui
│
└── EmployeeManagementSystem@Manideep.sln



---

## Author

Manideep Kandukuri

This project was developed as part of a technical assignment for an ASP.NET Developer position.  
The objective of this project was to demonstrate backend development skills using ASP.NET Core, API design, database integration and basic frontend integration.