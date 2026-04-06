
# Student Management API

## Tech Stack
- ASP.NET Core Web API (.NET 8)
- SQL Server
- Entity Framework Core
- JWT Authentication
- Swagger

## Features
- Get All Students
- Add Student
- Update Student
- Delete Student
- JWT Authentication
- Layered Architecture
- Global Exception Middleware

## Run Project

1. Create Database

```sql
CREATE TABLE Students(
Id INT IDENTITY PRIMARY KEY,
Name NVARCHAR(100),
Email NVARCHAR(100),
Age INT,
Course NVARCHAR(100),
CreatedDate DATETIME
)
```

2. Update connection string in appsettings.json

3. Run Project

4. Open Swagger

```
https://localhost:xxxx/swagger
```

## Login

POST /api/auth/login

```
{
"username":"admin",
"password":"admin123"
}
```

Use returned token in Authorization header

```
Bearer TOKEN
```
