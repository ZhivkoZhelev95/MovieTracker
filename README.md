# 🎬 MovieTracker

## About the Project

MovieTracker is a web application developed as part of
my ASP.NET Fundamentals and ASP.NET Advanced courses
at SoftUni.

The application allows users to explore movies, manage
personal watchlists, track watched movies, and share
ratings and reviews with the community.

Administrators can manage the movie collection and
monitor application statistics through a dedicated
administration dashboard.

## Features

### Public Features

- Browse the movie collection.
- View detailed movie information.
- Search movies by title.
- Filter movies by genre and director.
- Sort movies by title, release year and rating.
- Navigate movie collections using pagination.
- View community reviews and average ratings.
- Register and log in.

### Registered User Features

- Add movies to a personal watchlist.
- Remove movies from the watchlist.
- Mark movies as watched or unwatched.
- Submit movie reviews and ratings.
- Edit and delete personal reviews.
- Receive success and error notifications.

### Administrator Features

- Add new movies.
- Edit existing movie information.
- Delete movies.
- Access a dedicated Admin Area.
- View application statistics through an admin dashboard.

### Additional Features

- ASP.NET Core Identity authentication.
- Role-based authorization.
- Server-side and client-side validation.
- Anti-forgery protection on watchlist operations.
- Custom HTTP error pages.
- Centralized error handling.
- Reusable Razor partial views.
- Razor sections.
- Responsive dark-themed interface.
- Dependency injection.
- Asynchronous database operations.
- Unit testing of business logic.

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- ASP.NET Core Identity
- Entity Framework Core
- Microsoft SQL Server
- SQL Server LocalDB
- LINQ
- Razor Views
- HTML and CSS
- Bootstrap
- JavaScript
- NUnit
- Coverlet
- Git and GitHub

## Application Architecture

The application follows the Model-View-Controller
(MVC) architectural pattern.

Business logic is separated from controllers through
a dedicated service layer.

### Business Services

- MovieService
- WatchlistService
- ReviewService
- DashboardService

Services are registered through dependency injection
and communicate with the database using Entity
Framework Core.

## Database

MovieTracker uses Microsoft SQL Server to store
application data.

Entity Framework Core manages database relationships,
migrations and CRUD operations.

### Entity Models

| Entity | Description |
|---|---|
| Movie | Stores movie information |
| Genre | Represents movie categories |
| Director | Stores movie director information |
| Watchlist | Stores personal watchlist entries |
| Review | Stores user ratings and reviews |
| ApplicationUser | Extends ASP.NET Core Identity users |

## Authentication and Authorization

The application uses ASP.NET Core Identity to manage
authentication and role-based authorization.

### Roles

- User
- Administrator

Registered users can manage their own watchlists
and reviews.

Administrators have additional permissions to manage
movies and access the administration dashboard.

Roles are seeded automatically when the application
starts.

## How to Run the Project

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server LocalDB
- Entity Framework Core tools

### Installation

1. Clone the GitHub repository:

   ```bash
   git clone https://github.com/ZhivkoZhelev95/MovieTracker.git
   ```

2. Open MovieTracker.sln in Visual Studio.

3. Restore the NuGet packages.

4. Verify the DefaultConnection connection string
   in appsettings.json.

5. Open the Package Manager Console.

6. Select MovieTracker as the default project.

7. Apply the database migrations:

   ```powershell
   Update-Database
   ```

8. Configure administrator credentials using
   Visual Studio User Secrets.

9. Set MovieTracker as the startup project.

10. Build and run the application.

## Administrator Account Setup

Administrator credentials are not stored in the
source code or committed to the GitHub repository.

To configure an administrator account:

1. Right-click the MovieTracker project in Visual Studio.
2. Select Manage User Secrets.
3. Add the following configuration:

   ```json
   {
     "Administrator": {
       "Email": "admin@movietracker.com",
       "Password": "MovieTracker@2026!"
     }
   }
   ```

4. Save the file.
5. Start the application.
6. Log in using the configured administrator credentials.

The administrator account and required roles are
automatically seeded when the application starts.

The credentials above are example credentials for
local testing only.

If administrator credentials are not configured,
the application will still run, but no new
administrator account will be created.

Use an email address that is not already registered
as a regular user.

User Secrets are excluded from the GitHub repository.

## Unit Testing

The solution contains a dedicated NUnit test project:

MovieTracker.Tests

The tests use the Entity Framework Core InMemory
database provider to test business logic independently
of the production SQL Server database.

The following services are tested:

- MovieService
- WatchlistService
- ReviewService
- DashboardService

### Running the Tests

Run all tests through Visual Studio Test Explorer
or execute the following command from the solution
directory:

```bash
dotnet test
```

### Code Coverage

Generate a code coverage report using:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

The measured business service line coverage is:

| Service | Line Coverage |
|---|---:|
| MovieService | 100% |
| WatchlistService | 100% |
| ReviewService | 100% |
| DashboardService | 100% |
| Total Business Service Coverage | 100% |

All 301 measured executable lines across the four
business service files are covered by unit tests.

This percentage refers specifically to the business
service layer, not the entire application.

## Educational Purpose

MovieTracker was developed as an individual
educational project for the ASP.NET Fundamentals
and ASP.NET Advanced courses at SoftUni.

The project demonstrates practical knowledge of
web development, database management, authentication,
authorization, software architecture and unit testing.

## Author

Zhivko Zhelev

Developed in 2026.