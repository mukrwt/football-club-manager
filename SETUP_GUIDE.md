# Football Club Manager — Setup Guide

## What you have

```
FootballClubManager/
├── Backend/
│   ├── FootballClubManager.sln
│   └── FootballClubManager.Api/       <- open this in Visual Studio
│       ├── Controllers/               (Auth, Clubs, Players, Lookups)
│       ├── Models/                    (User, Club, Player, Country, Position, PositionGroup)
│       ├── DTOs/                      (request/response shapes)
│       ├── Data/                      (DbContext + seed data + first-user creation)
│       ├── Services/                  (JWT token generation, claims helpers)
│       ├── Program.cs                 (app startup: auth, CORS, Swagger)
│       └── appsettings.json           (connection string, JWT secret, first admin)
└── Frontend/                          <- React (Vite) app
    └── src/
        ├── api/                       (axios client + endpoint functions)
        ├── context/AuthContext.jsx    (login state, JWT storage)
        ├── components/                (Navbar, ProtectedRoute)
        └── pages/                     (Login, Clubs, Players, Users)
```

## Prerequisites

1. **Visual Studio 2022** (Community edition is free) — with the **"ASP.NET and web development"** workload installed
2. **SQL Server** — Express edition is fine (free) — either already installed, or grab it from Microsoft's site
3. **Node.js** (v18+) — for the React frontend — free, from nodejs.org

---

## Step 1 — Backend setup

1. Open `Backend/FootballClubManager.sln` in Visual Studio.
2. Visual Studio should auto-restore the NuGet packages on load. If not: right-click the solution → **Restore NuGet Packages**.
3. Open `appsettings.json` and update two things:
   - **Connection string** — make sure `Server=localhost\SQLEXPRESS` matches your actual SQL Server instance name. If you installed default SQL Server (not Express), it might just be `Server=localhost` or `Server=.`. You can check your instance name in SQL Server Configuration Manager.
   - **Jwt:Key** — replace the placeholder with any long random string (32+ characters). This signs your login tokens.
   - **FirstAdmin** — the username/password for the first SuperManager account that gets created automatically the first time you run the app.

4. **Create the database migration.** Open the Package Manager Console in Visual Studio (`Tools → NuGet Package Manager → Package Manager Console`) and run:
   ```
   Add-Migration InitialCreate
   ```
   This generates the migration files based on the models. Then run the app (F5) — `Program.cs` automatically calls `Database.Migrate()` on startup, which creates the actual database and tables in SQL Server, and seeds the lookup data (countries, positions) plus your first SuperManager user.

5. The app should launch Swagger in your browser at something like `https://localhost:5081/swagger`. Try logging in via `POST /api/auth/login` with your FirstAdmin credentials to confirm it works.

   **Note the port** your API is running on (shown in the browser URL) — you'll need it in Step 2.

---

## Step 2 — Frontend setup

1. Open a terminal in the `Frontend` folder.
2. Install dependencies:
   ```
   npm install
   ```
3. Open `src/api/client.js` and confirm `API_BASE_URL` matches your backend's actual URL/port from Step 1 (default assumed: `http://localhost:5080/api`).
4. Run the dev server:
   ```
   npm run dev
   ```
5. Open the printed URL (default `http://localhost:5173`) in your browser.

---

## Step 3 — First login

1. Log in with the FirstAdmin username/password from `appsettings.json`.
2. You're now logged in as a **SuperManager** — you'll see a "Users" tab in the nav.
3. Go to **Users** and create your first real Manager (or another SuperManager) account.
4. Go to **Clubs** and create a club — pick a country from the dropdown (starter list has 10 countries; add more via `POST /api/countries` in Swagger, or I can add a UI for that later).
5. Go to **Players** and create players, assigning them to clubs and picking positions from the seeded dropdown (Goalkeeper, Center-Back, Striker, etc.)

---

## How the RBAC works

- **Manager** — only sees/edits clubs where they're the `ManagerId`, and only players belonging to those clubs.
- **SuperManager** — sees/edits everything, and can assign a club to any manager via the "Manager" dropdown when creating/editing a club.
- The role is stored in the JWT token as a claim, and every Clubs/Players API call filters data server-side based on that claim — so it's enforced in the backend, not just hidden in the UI.

## Common issues

- **"Cannot connect to SQL Server"** — double check the `Server=` part of your connection string matches your actual instance name (SQL Server Configuration Manager → SQL Server Services will show it).
- **CORS errors in browser console** — make sure the frontend's port (5173 by default) is listed in `Program.cs` under `AllowReactApp` CORS policy, and that the backend is actually running.
- **401 Unauthorized right after login** — check that `Jwt:Key` in `appsettings.json` is the same value the token was signed with (don't change it after logging in, or existing tokens become invalid — that's expected).

---

## Natural next steps (once this is working)

- Add a UI page for managing Countries (currently API-only)
- Add pagination/search to the Clubs and Players tables
- Add a "My Dashboard" summary page (total clubs, players, etc.)
- Add player photo uploads
- Move the JWT secret out of `appsettings.json` into User Secrets or environment variables for better security

Ping me with any error messages as you go through these steps — I'll help you debug them.
