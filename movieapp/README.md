# MovieHub: A Beginner's Guide to Building a .NET Web App

A full-stack movie review web application built with **ASP.NET Core**, **Blazor**, **Entity Framework Core**, and **SQLite**. This project is designed to help beginners understand how to build a real-world web application with .NET from scratch, covering authentication, a database, and an interactive frontend.

> **Repository:** https://github.com/meshtirop1/movies.git


## Before You Do Anything: Read This First

It is very tempting to clone this repository, run `dotnet run`, and expect everything to work. Please resist that temptation.

**Cloning and running will not teach you anything on its own.**

This README is not just setup instructions, it is the actual learning material. Every section explains not only *what* to do but *why* it works, and *what to do when it does not*. If you skip straight to running the code, you will have a working app but no understanding of how it was built or how to fix it when something breaks.

Read this README from top to bottom, at least once, before you touch the keyboard.


## Why This Project Exists: A Note on How to Learn .NET

This project is built on a simple belief: **instruction-based learning beats video-based learning**, especially for beginners.

Here is why.

When you follow a YouTube tutorial, the video ends with the instructor saying *"and there you go, it works!"* and it does work, on their machine. But on your machine, something is different. Maybe a package version changed. Maybe a file is in the wrong folder. Maybe a step was skipped because it seemed obvious to the instructor. You pause, rewind, watch again. You Google the error. You find a Stack Overflow answer from 2019 that does not quite apply. Forty minutes later, you are frustrated and have learned nothing except that your computer hates you.

**This project is different.** You have the full, working source code in front of you. Every file is there. Every line is readable. When something goes wrong (and something will go wrong, that is normal) you can open the exact file, read the exact line, and trace the exact error. You are not trying to match what is on a screen. You are working with real code in a real project.

This is also the foundation of how professional .NET developers actually work. They do not watch videos. They read documentation, they read code, they read error messages, and they fix things. This project is your first step into that mindset.

**What you build here is small, but what you learn is not.**

Authentication, databases, a frontend, CRUD operations, these are the same building blocks used in enterprise .NET applications. Once you understand how they connect in this small movie app, you will be able to read and understand far larger codebases.

So do not rush. Read each section. Try to understand what each file does before you run anything. When something breaks, treat it as part of the learning, not a failure.


## What You Will Learn

By studying and running this project, you will understand how to:

- Set up an ASP.NET Core web application
- Build interactive UI pages with Blazor (no JavaScript needed)
- Connect to a database using Entity Framework Core (ORM)
- Create, read, update, and delete records (CRUD)
- Add user registration and login with ASP.NET Identity
- Protect pages so only logged-in users can access them
- Seed a database with initial data on first run
- Structure a real .NET project


## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 10 |
| Frontend | Blazor Server (Razor Components) |
| Database | SQLite |
| ORM | Entity Framework Core 10 |
| Authentication | ASP.NET Identity |
| Language | C# |
| IDE (recommended) | JetBrains Rider or Visual Studio |


## Prerequisites

Before running this project, make sure you have the following installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/downloads)
- A code editor: [Visual Studio](https://visualstudio.microsoft.com/), [JetBrains Rider](https://www.jetbrains.com/rider/), or [VS Code](https://code.visualstudio.com/)
- Basic understanding of C# syntax (classes, methods, variables)

### Verify your setup

Open a terminal and run:

```bash
dotnet --version
git --version
```

Both commands should print a version number without errors.

> **If `dotnet` is not found:** Visit https://dotnet.microsoft.com/download, download the .NET 10 SDK installer for your operating system, run it, then close and reopen your terminal and try again.

> **If `git` is not found:** Visit https://git-scm.com/downloads, download Git for your OS, install it with default settings, then reopen your terminal and try again.


## Getting Started

### 1. Clone the repository

Open a terminal and run:

```bash
git clone https://github.com/meshtirop1/movies.git
cd movies
```

> **If cloning fails:** Make sure you have Git installed and an internet connection. If you get a "repository not found" error, check that the URL is correct. You can also download the project as a ZIP from GitHub (click the green **Code** button, then **Download ZIP**), extract it, and open the folder in your IDE.

### 2. Navigate into the project folder

```bash
cd movieapp
```

Your terminal should now be inside the folder that contains `movieapp.csproj`.

> **If you get "no such file or directory":** Run `ls` (Mac/Linux) or `dir` (Windows) to see what folders are available, then `cd` into the correct one.

### 3. Restore dependencies

```bash
dotnet restore
```

This downloads all the NuGet packages the project needs.

> **If restore fails:** Check your internet connection. If you are behind a corporate proxy or firewall, you may need to configure NuGet to use your proxy settings. Also make sure you are running .NET 10 (`dotnet --version`).

### 4. Run the application

```bash
dotnet run
```

> **If you get a build error:** Read the error message carefully. It usually tells you exactly which file and line the problem is on. Common causes are a missing package (run `dotnet restore`) or the wrong .NET version installed.

### 5. Open your browser

Look at your terminal output for a line like:

```
Now listening on: https://localhost:5001
```

Open that URL in your browser. If you see a certificate warning, click **Advanced** then **Proceed** (this is normal for local development).

> **If the browser says "connection refused":** The app may not have started successfully. Check your terminal for any red error messages. Make sure no other app is already using port 5001. If it is, you can change the port in `Properties/launchSettings.json`.

That's it. The app will automatically:
- Create the SQLite database (`movies.db`) on first run
- Seed 10 sample movies into the database
- Be ready to use


## Project Structure

```
movieapp/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor     # The main page layout (wraps all pages)
│   │   └── NavMenu.razor        # The navigation bar at the top
│   ├── Pages/
│   │   ├── Home.razor           # Movie listing with search and filter
│   │   ├── Detail.razor         # View a single movie's details
│   │   ├── Add.razor            # Form to add a new movie
│   │   ├── Edit.razor           # Form to edit an existing movie
│   │   ├── Login.razor          # Sign in page
│   │   ├── Register.razor       # Create account page
│   │   └── Logout.razor         # Sign out
│   ├── App.razor                # Root component, sets up auth and routing
│   └── Routes.razor             # Configures the Blazor router
├── AppDbContext.cs              # Database context, defines your tables
├── AppUser.cs                   # Custom user model (extends Identity's default user)
├── movie.cs                     # The Movie model (defines the movies table columns)
├── DataSeeder.cs                # Fills the database with sample data on first run
├── Program.cs                   # App startup, registers all services and middleware
├── movieapp.csproj              # Project file, lists packages and .NET version
├── movies.db                    # SQLite database file (created automatically)
└── wwwroot/                     # Static files (CSS, images)
```


## Features

### Browse Movies
The home page (`/`) displays all movies in a grid. Each card shows the title, genre, year, star rating, and a short description.

> **If no movies appear:** The database may be empty. Stop the app, delete `movies.db`, `movies.db-shm`, and `movies.db-wal` if they exist, then run again. The seeder will repopulate 10 movies.


### Search and Filter
On the home page you can:
- Type in the search box to filter movies by title in real time
- Use the genre dropdown to show only movies of a specific genre

Both work together. Blazor re-renders the list automatically without any page reload.

> **If search is not responding to typing:** The Blazor circuit (WebSocket connection) may not be active. Hard-refresh the page with `Ctrl+Shift+R` (or `Cmd+Shift+R` on Mac). If it still does not work, check the browser console (F12, Console tab) for errors.


### View Movie Details
Click on any movie card to open the detail page (`/movie/{id}`). This shows the full overview, rating, year, and genre, plus Edit and Delete buttons.

> **If clicking a card does nothing:** Make sure you are not clicking on the Edit or Delete buttons inside the card, those have their own actions. Click the card itself (title or poster area). If it still does not work, refresh the page.

> **If you see "Movie not found":** The movie ID in the URL does not exist in the database. Go back to the home page (`/`) and click a movie from the list.


### Add a Movie
Click **Add Movie** in the navigation bar to open a form (`/add`) where you can fill in:
- Title
- Genre (selected from a dropdown)
- Year
- Rating (click the stars to select 1 to 5)
- Description

Click **Add Movie** to save it to the database and return to the home page.

> **If the Add Movie link is not visible in the nav bar:** You need to be logged in. Register an account or log in first.

> **If the form submits but nothing is saved:** Make sure all fields are filled in. The form validates Title, Genre, and Rating. You will see a warning message if any of these are missing.

> **If you get a database error:** The `movies.db` file may be locked or corrupted. Stop the app, delete all three database files (`movies.db`, `movies.db-shm`, `movies.db-wal`), and run again.


### Edit a Movie
On any movie card or the detail page, click **Edit** to open the edit form (`/edit/{id}`). All existing values are pre-filled. Make your changes and click **Save Changes**.

> **If the edit form is blank with no pre-filled values:** This can happen if you navigate directly to the edit URL. Go back to the home page and click **Edit** from a movie card instead.

> **If Save Changes does not redirect you back home:** Check that Title, Genre, and Rating are all filled in. The form will show a warning and stay on the page if any are missing.


### Delete a Movie
On any movie card (home page) or the detail page, click **Delete**. The movie is immediately removed from the database and the list updates.

> **If Delete does not seem to work:** Refresh the page. If the movie is still there after a refresh, check the browser console (F12, Console tab) for any errors. The Blazor circuit may have disconnected and refreshing will reconnect it.


### User Registration
Go to `/register` or click **Register** in the nav bar. Fill in:
- Full name
- Email address
- Password (minimum 6 characters)

After registering you are redirected to the login page with a success message.

> **If registration fails with "Email may already be in use":** That email address already has an account. Use a different email or go to the login page and sign in.

> **If the form submits but nothing happens:** Make sure your password is at least 6 characters. Also check that the email is in a valid format (e.g. `user@example.com`).

> **If you get a server error (500):** The database may not have been created yet. Stop the app, delete any existing `movies.db*` files, and run again so the database is recreated fresh.


### User Login
Go to `/login` or click **Login** in the nav bar. Enter your email and password. After a successful login you are redirected to the home page and the nav bar shows your name and a Logout button.

> **If you see "Invalid email or password":** Double-check your email and password. Passwords are case-sensitive. If you have forgotten your password, you will need to register a new account as there is no password reset in this project by default.

> **If login succeeds but you are still shown as not logged in:** Hard-refresh the page (`Ctrl+Shift+R`). If the problem persists, clear your browser cookies for `localhost` and try again.


### Logout
Click **Logout** in the navigation bar. You are immediately signed out and redirected to the login page.

> **If the Logout button is not visible:** You are not currently logged in. The nav bar shows Login and Register links when you are not authenticated.

> **If clicking Logout does nothing:** Refresh the page first to reconnect the Blazor circuit, then try again.


## Key Concepts Explained

### What is Blazor?

Blazor lets you build interactive web UIs using C# instead of JavaScript. Each `.razor` file is a component, it contains HTML markup and C# logic together.

```razor
@* This is a Razor component *@
<h1>@title</h1>
<button @onclick="ChangeTitle">Click me</button>

@code {
    string title = "Hello";

    void ChangeTitle()
    {
        title = "You clicked!";
    }
}
```

In this project, **Blazor Server** is used. This means the UI runs on the server and communicates with the browser over a WebSocket connection. The browser always shows the latest state without you writing any JavaScript.


### What is Entity Framework Core?

Entity Framework Core (EF Core) is an ORM. It lets you work with your database using C# classes instead of writing SQL queries.

**Step 1: Define a model (a C# class that maps to a table)**

```csharp
// movie.cs
public class Movie
{
    public int Id { get; set; }       // Primary key, EF creates this automatically
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Rating { get; set; }
    public string Description { get; set; } = "";
    public int Year { get; set; }
}
```

**Step 2: Register it in the DbContext**

```csharp
// AppDbContext.cs
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies { get; set; } // This becomes the "Movies" table
}
```

**Step 3: Use it in your pages**

```csharp
// Inside a Razor component
@inject AppDbContext Db

// Get all movies
var movies = Db.Movies.ToList();

// Add a movie
Db.Movies.Add(newMovie);
Db.SaveChanges();

// Delete a movie
Db.Movies.Remove(movie);
Db.SaveChanges();
```

No SQL required. EF Core translates your C# into SQL behind the scenes.


### What is ASP.NET Identity?

ASP.NET Identity is a built-in system for handling users: registration, login, logout, and password hashing. It creates all the necessary database tables automatically.

To extend the default user with extra fields (like `FullName`), you create a custom user class:

```csharp
// AppUser.cs
public class AppUser : IdentityUser
{
    // IdentityUser already gives you: Email, PasswordHash, UserName, Id
    public string FullName { get; set; } = ""; // We added this
}
```

To use Identity, register it in `Program.cs`:

```csharp
builder.Services.AddIdentity<AppUser, IdentityRole>(options => {
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = false;
    // ... other password rules
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();
```


### How Program.cs Wires Everything Together

`Program.cs` is the entry point of the app. It does two things:

1. **Registers services:** tells the app what is available (database, auth, Blazor, etc.)
2. **Configures the request pipeline:** what happens to each incoming HTTP request

```csharp
// Register services
builder.Services.AddDbContext<AppDbContext>(...);            // Database
builder.Services.AddIdentity<AppUser, IdentityRole>(...);   // Auth
builder.Services.AddRazorComponents()...;                   // Blazor
builder.Services.AddCascadingAuthenticationState();         // Share auth state across components

// Build the app
var app = builder.Build();

// Configure middleware (order matters!)
app.UseAuthentication();       // Who are you?
app.UseAuthorization();        // Are you allowed?
app.MapRazorComponents<App>(); // Serve Blazor pages

app.Run(); // Start the server
```


### How Data Seeding Works

`DataSeeder.cs` fills the database with 10 sample movies the first time you run the app. It checks if any movies already exist before inserting:

```csharp
public static void Seed(AppDbContext db)
{
    if (db.Movies.Any()) return; // Don't seed if movies already exist

    db.Movies.AddRange(new List<Movie> {
        new Movie { Title = "Inception", Genre = "Sci-Fi", Rating = 5, Year = 2010, Description = "..." },
        // ... more movies
    });

    db.SaveChanges();
}
```

This is called in `Program.cs` after the database is created:

```csharp
db.Database.EnsureCreated(); // Create tables if they don't exist
DataSeeder.Seed(db);         // Insert sample data if empty
```


## Database Reset

If you want to start with a completely fresh database:

1. **Stop the application** (important, the files are locked while the app is running)
2. Delete these three files from the project folder:
   - `movies.db`
   - `movies.db-shm`
   - `movies.db-wal`
3. Run the app again. It will recreate the database with the 10 seeded movies.

> **Always delete all three files together.** SQLite uses the `-wal` and `-shm` files as a transaction log. Leaving them behind will restore your old data even after deleting `movies.db`.

> **If the files cannot be deleted ("in use by another process"):** The app is still running. Stop it fully in your IDE or terminal (`Ctrl+C`), wait a few seconds, then try deleting again. If still locked, restart your computer and delete before opening the project.


## How to Extend This Project

Once you are comfortable with the code, try these challenges:

- **Add an image URL field** to the Movie model and display it on the card
- **Add a Review/Comments feature:** create a new `Review` model linked to a Movie
- **Protect Add/Edit/Delete:** use `[Authorize]` attribute so only logged-in users can modify movies
- **Add pagination:** show 6 movies per page instead of all at once
- **Switch to PostgreSQL:** replace the SQLite package with `Npgsql.EntityFrameworkCore.PostgreSQL` and update the connection string in `Program.cs`
- **Add a user profile page:** show the logged-in user's name and let them change their password


## Troubleshooting

### The app will not start

- Run `dotnet restore` first to make sure all packages are downloaded
- Make sure you are in the correct folder (the one with `movieapp.csproj`)
- Check that .NET 10 is installed: `dotnet --version`
- Read the full error message in the terminal. It usually names the file and line causing the problem.

### The app shows old data even after I deleted the database

You must delete all three files: `movies.db`, `movies.db-shm`, and `movies.db-wal`. Deleting only `movies.db` leaves the WAL log behind, which SQLite uses to restore the data. Also make sure the app is stopped before deleting.

### The database files cannot be deleted

The app is still running and holding a lock on the files. Stop the app completely (`Ctrl+C` in terminal or the Stop button in your IDE), wait a moment, then delete. If they are still locked after stopping, restart your computer.

### Buttons and clicks are not responding

The Blazor WebSocket circuit may have disconnected. Try:
1. Hard-refresh the page: `Ctrl+Shift+R` (Windows/Linux) or `Cmd+Shift+R` (Mac)
2. Open browser dev tools (F12), go to the Console tab and look for red error messages
3. Open browser dev tools, go to the Network tab and check if `blazor.web.js` loaded successfully
4. If you see a "Reconnecting..." banner on the page, wait for it to reconnect automatically

### Login or Register is not working

- Make sure the email is in a valid format (`user@example.com`)
- Password must be at least 6 characters
- If you see "Email may already be in use", try a different email or go to Login
- If the form just reloads with no message, check the browser console (F12) for errors
- If the database was just reset, all user accounts are deleted and you need to register again

### The detail or edit page says "Movie not found"

- Do not type movie URLs manually, always click from the home page
- If you just deleted and reset the database, the movie IDs have changed and old bookmarked URLs will no longer work
- Go to `/` and click a movie from the list

### Certificate warning in the browser

This is normal for local development. Click **Advanced** then **Proceed to localhost** (Chrome) or **Accept the Risk and Continue** (Firefox). To avoid this permanently, run:

```bash
dotnet dev-certs https --trust
```

Then restart the app and browser.

### Port already in use

If you see `Address already in use` or `Failed to bind`, another process is using port 5001. Either stop that process, or change the port in `Properties/launchSettings.json`:

```json
"applicationUrl": "https://localhost:5002;http://localhost:5003"
```


## License

This project is open source and free to use for learning purposes.
