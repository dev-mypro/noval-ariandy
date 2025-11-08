# User Management System - Setup & Run Guide

Using .NET 9.0 ASP.NET Core Web API with MySQL database, JWT authentication, and Docker.

---

## Quick Start with Docker

### 1. Clone and navigate to project
```powershell
cd tes_case
```

### 2. Generate JWT Key (PowerShell)
```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

### 3. Configure `.env` file
The `.env` file is already configured with default values:

```env
# MySQL settings
MYSQL_ROOT_PASSWORD=your_root_password
MYSQL_DATABASE=your_database_name
MYSQL_USER=your_username
MYSQL_PASSWORD=your_user_password

# Connection string
CONNECTIONSTRING=Server=db;Port=3306;Database=your_database_name;User=your_username;Password=your_user_password;

# JWT key (replace with your generated key for production)
JWT_KEY=Generated_JWT_Key
```

### 4. Run with Docker Compose
```powershell
docker-compose up --build -d
```

### 5. Seed the database (Optional)
This creates 4 test users for development:
```powershell
docker-compose exec app dotnet tes_case.dll --seed
```

**Test Users Created:**
- Email: `user1@example.com` / Password: `Password1!`
- Email: `user2@example.com` / Password: `Password2!`
- Email: `user3@example.com` / Password: `Password3!`
- Email: `user4@example.com` / Password: `Password4!`

**Note:** Seeding only runs if the database is empty. It will skip if users already exist.

### 6. Access the application
- **Login page**: http://localhost:8080/index.html

### 7. Stop the containers
```powershell
docker-compose down
```

---

## Run Locally (Without Docker)

### 1. Start MySQL in Docker (or use local MySQL)
```powershell
docker-compose up db -d
```

### 2. Configure `appsettings.Development.json`
Create or update `appsettings.Development.json` with your settings:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=tes_case;User=tes_db_user;Password=Lightn123;"
  },
  "JWT_KEY": "6d9hZ3VqQ2p4V2RrYm9tVnZ4Q2x1SGpYbklqQmFzZTY0S2V5MTE="
}
```

**Note:** This file is gitignored. Copy the values from your `.env` file or use the defaults above for local development.

### 3. Run the application
```powershell
cd tes_case
dotnet run
```

### 4. Seed the database (Optional)
Open a new terminal and run:
```powershell
cd tes_case
dotnet run -- --seed
```
This creates 4 test users (see test credentials above in Docker section).

### 5. Access the application
- **Web UI**: http://localhost:5107/

---

## Project Structure

```
tes_case/
├── Controllers/           # API endpoints (Auth, User)
├── Data/                  # DbContext, Migrations, Seeder
├── Models/                # Entity models (User)
├── Repositories/          # Data access layer
├── Services/              # Business logic (JWT, Auth)
├── page/                  # Static HTML/CSS files
│   ├── index.html        # Login/Register (with tabs)
│   ├── home.html         # Dashboard with statistics
│   ├── manage.html       # User management table
│   ├── update.html       # Edit user form
│   └── style.css         # Shared stylesheet
├── appsettings.json       # App configuration
├── Program.cs             # App startup
└── Dockerfile             # Multi-stage Docker build
```

---

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token
- `POST /api/auth/logout` - Logout (clears cache)
- `GET /api/auth/me` - Get current user info

### User Management (Requires JWT)
- `GET /api/user` - Get all users
- `GET /api/user/{id}` - Get user by ID
- `PUT /api/user/{id}` - Update user
- `DELETE /api/user/{id}` - Delete user

---

## Security Features

### Password Requirements
- Minimum 8 characters
- At least 1 uppercase letter
- At least 1 lowercase letter
- At least 1 number
- At least 1 symbol (!@#$%^&*...)

### Login Protection
- Maximum 5 failed attempts
- 5-minute cooldown after failed attempts
- Client-side tracking via localStorage

### JWT Token
- 6-hour expiry
- Required for all user management endpoints
- Stored in localStorage

---

### Caching
- User list cached for 60 seconds
- Cache invalidated on create/update/delete operations
- Cache key: `"UserList"`

---

