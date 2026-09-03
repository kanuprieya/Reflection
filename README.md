# Reflection (BlueMirror)

Reflection is an ASP.NET Core MVC web app for browsing artists, albums and tracks via the **Spotify Web API**, with user accounts and a personal favorites list backed by SQL Server.

## What it does

- **Browse music** — search artists, drill into an artist's albums, then an album's tracks, all pulled live from Spotify.
- **Accounts** — register/login with a username + password (SHA-256 hashed), session-based auth via cookies.
- **Favorites** — logged-in users can save/remove tracks; favorites are scoped per user in the database.

## Architecture

The solution is a classic **N-tier / layered architecture**, split into four projects so that each layer only depends on the one below it:

| Layer | Project | Responsibility |
|---|---|---|
| Presentation | `BlueMirror.Web` | ASP.NET Core MVC — Controllers, Views, session/cookie auth, action filters |
| Business Logic | `BlueMirror.BLL` | Services that hold app logic and talk to Spotify's API |
| Data Access | `BlueMirror.DAL` | EF Core `AppDbContext`, repositories, migrations |
| Shared Models | `BlueMirror.Models` | Entities (DB tables) and ViewModels (shapes sent to Views), referenced by every layer |

Data flows one direction — **Web → BLL → DAL → Database** — while `BlueMirror.Models` is a shared dependency every layer can see. The BLL is also where the outbound call to the external **Spotify Web API** happens, so the Web layer never talks to Spotify directly.

### Diagram

```mermaid
flowchart TB
    Browser["Browser"]

    subgraph Web["BlueMirror.Web — Presentation"]
        Controllers["Controllers\nHomeController · AccountController · FavoritesController"]
        Filters["RequireSpotifyTokenAttribute\n(action filter)"]
        Auth["Cookie Auth + Session\n(Username, FirstName, SpotifyAccessToken)"]
    end

    subgraph BLL["BlueMirror.BLL — Business Logic"]
        SpotifyAuthSvc["SpotifyAuthService\n(client-credentials token)"]
        SpotifySvc["SpotifyService\n(search artist / albums / tracks)"]
        FavSvc["FavoriteService"]
        UserSvc["UserService"]
    end

    subgraph DAL["BlueMirror.DAL — Data Access"]
        FavRepo["FavoriteRepository"]
        UserRepo["UserRepository"]
        Ctx["AppDbContext (EF Core)"]
    end

    subgraph Models["BlueMirror.Models — Shared"]
        Entities["Entities\nUser · Favorite"]
        VMs["ViewModels\nArtist · Album · Track · Login · Register"]
    end

    DB[("SQL Server\nREFLECTION db")]
    Spotify(["Spotify Web API\n(external)"])

    Browser --> Controllers
    Controllers --> Filters
    Controllers --> Auth
    Controllers --> SpotifySvc
    Controllers --> FavSvc

    SpotifySvc --> SpotifyAuthSvc
    SpotifyAuthSvc -- "HTTPS: OAuth token" --> Spotify
    SpotifySvc -- "HTTPS: search/albums/tracks" --> Spotify

    FavSvc --> FavRepo
    UserSvc --> Ctx
    FavRepo --> Ctx
    UserRepo --> Ctx
    Ctx --> DB

    Controllers -.-> VMs
    Ctx -.-> Entities
```

### Request flow examples

**Browsing an artist's tracks**
1. `HomeController.Tracks(albumId)` receives the request.
2. It calls `SpotifyService.GetAlbumTracksAsync`, which first asks `SpotifyAuthService` for an access token (Spotify's client-credentials OAuth flow) and then calls Spotify's `/albums/{id}/tracks` endpoint.
3. For the signed-in user, `FavoriteService.ExistsAsync` checks the local database (via `FavoriteRepository` → `AppDbContext`) to mark which tracks are already favorited.
4. Results are mapped into `TrackViewModel`s and rendered by the view.

**Adding a favorite**
1. `FavoritesController.Add` reads the username from session (login required).
2. `FavoriteService.AddToFavoritesAsync` checks for an existing row, then `FavoriteRepository` inserts a `Favorite` row (composite key: `TrackId` + `Username`) via EF Core.

**Login**
1. `AccountController.Login` hashes the submitted password (SHA-256) and compares it against the stored hash in the `Users` table.
2. On success, `Username` and `FirstName` are stored in the session and used across the app (favorites lookups, layout greeting, etc).

## Tech stack

- ASP.NET Core MVC (.NET 9)
- Entity Framework Core + SQL Server (LocalDB by default)
- Spotify Web API (client-credentials flow) via `HttpClient` + `Newtonsoft.Json`
- Cookie authentication + server-side session state

## Project structure

```
BlueMirror/
├── BlueMirror.Web/        # Controllers, Views, Filters, Program.cs (composition root)
├── BlueMirror.BLL/        # Services: SpotifyAuthService, SpotifyService, FavoriteService, UserService
├── BlueMirror.DAL/        # AppDbContext, Repositories, EF Core Migrations
└── BlueMirror.Models/     # Entities (User, Favorite) and ViewModels
```

## Getting started

1. **Spotify credentials** — create an app at the [Spotify Developer Dashboard](https://developer.spotify.com/dashboard) and set `Spotify:ClientId` / `Spotify:ClientSecret` in `BlueMirror.Web/appsettings.json` (or, better, via [.NET user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) so they aren't checked into source control).
2. **Database** — update `ConnectionStrings:DefaultConnection` if not using LocalDB, then run migrations:
   ```
   dotnet ef database update --project BlueMirror/BlueMirror.DAL --startup-project BlueMirror/BlueMirror.Web
   ```
3. **Run**:
   ```
   dotnet run --project BlueMirror/BlueMirror.Web
   ```
4. Register an account, log in, and start browsing artists.

> **Note:** the checked-in `appsettings.json` currently contains a live Spotify client ID/secret. Rotate that secret in the Spotify dashboard and move credentials to user-secrets/environment variables before treating this repo as public-safe.
