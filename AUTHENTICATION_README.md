# Authentication and Authorization System

This project now includes a complete authentication and authorization system with role-based access control.

## Features

### Authentication
- **JWT Token-based Authentication**: Secure token-based authentication using JSON Web Tokens
- **User Registration**: New users can register with username, email, and password
- **User Login**: Secure login with password hashing
- **Automatic Token Management**: Tokens are automatically included in API requests

### Authorization
- **Role-based Access Control**: Two user roles - Admin and User
- **Admin Privileges**: Only admins can start scraping jobs and access administrative functions
- **User Restrictions**: Regular users can only view jobs assigned to them
- **Protected Routes**: Authentication guards protect sensitive pages

## User Roles

### Admin Role
- Can start new scraping jobs
- Can view all jobs and data
- Can delete jobs and clear data
- Can access all administrative functions
- Can manage master jobs

### User Role
- Can only view jobs assigned to them
- Cannot start new scraping jobs
- Cannot access administrative functions
- Can view job data for assigned jobs

## Default Admin Account

When the application starts for the first time, a default admin account is automatically created:

- **Username**: `admin`
- **Password**: `admin123`
- **Email**: `admin@gharpe.com`
- **Role**: Admin

**Important**: Change the default password after first login for security.

## API Endpoints

### Authentication Endpoints
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `GET /api/auth/me` - Get current user info

### Protected Endpoints
All scraping endpoints now require authentication:
- `POST /api/scraping/start` - Admin only
- `GET /api/scraping/jobs` - User-specific data
- `DELETE /api/scraping/jobs` - Admin only
- `DELETE /api/scraping/jobs-data` - Admin only
- `DELETE /api/scraping/logs` - Admin only

## Database Changes

The following database changes were made:
- Added `Users` table with authentication fields
- Added user relationships to `ScrapingJobs` table
- Added foreign key constraints for user assignments

## Security Features

- **Password Hashing**: Passwords are hashed using SHA256
- **JWT Tokens**: Secure token-based authentication
- **Role Validation**: Server-side role validation on all protected endpoints
- **Token Expiration**: JWT tokens expire after 7 days
- **Unique Constraints**: Username and email must be unique

## Usage

### For Users
1. Navigate to `/register` to create a new account
2. Login at `/login` with your credentials
3. View your assigned jobs on the dashboard
4. Use the logout button to sign out

### For Administrators
1. Login with admin credentials
2. Access all scraping functionality
3. Manage jobs and view all data
4. Start new scraping jobs as needed

## Configuration

JWT configuration is in `OtpScraper.Api/appsettings.json`:
```json
{
  "Jwt": {
    "Key": "your-super-secret-jwt-key-change-this-in-production"
  }
}
```

**Important**: Change the JWT key in production for security.

## Migration

The database migration `AddUserTable` was created and applied. This migration:
- Creates the Users table
- Adds user relationships to ScrapingJobs
- Sets up foreign key constraints
- Creates indexes for performance

## Files Added/Modified

### New Files
- `OtpScraper.Shared/Models/User.cs` - User model
- `OtpScraper.Shared/DTOs/AuthDTOs.cs` - Authentication DTOs
- `OtpScraper.Api/Services/IAuthService.cs` - Auth service interface
- `OtpScraper.Api/Services/AuthService.cs` - Auth service implementation
- `OtpScraper.Api/Controllers/AuthController.cs` - Auth controller
- `OtpScraper.Api/Attributes/AuthorizeAttribute.cs` - Authorization attribute
- `OtpScraper.Api/Services/DatabaseSeeder.cs` - Database seeder
- `OtpScraper.Web/Services/AuthService.cs` - Web auth service
- `OtpScraper.Web/Services/AuthenticatedHttpClientHandler.cs` - HTTP client handler
- `OtpScraper.Web/Components/AuthGuard.razor` - Authentication guard
- `OtpScraper.Web/Pages/Login.razor` - Login page
- `OtpScraper.Web/Pages/Register.razor` - Registration page

### Modified Files
- `OtpScraper.Shared/Models/ScrapingJob.cs` - Added user relationships
- `OtpScraper.Api/Data/ScrapingDbContext.cs` - Added User entity and relationships
- `OtpScraper.Api/Controllers/ScrapingController.cs` - Added authorization attributes
- `OtpScraper.Api/Services/ScrapingService.cs` - Added user filtering
- `OtpScraper.Api/Program.cs` - Added auth service registration
- `OtpScraper.Api/appsettings.json` - Added JWT configuration
- `OtpScraper.Web/Program.cs` - Added auth services
- `OtpScraper.Web/Pages/Dashboard.razor` - Added role-based UI
- `OtpScraper.Web/Shared/NavMenu.razor` - Added user info and logout
- `OtpScraper.Web/Components/_Imports.razor` - Added service imports 