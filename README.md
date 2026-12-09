# Managing State

A full-stack .NET sample that demonstrates interactive Blazor components and browser-based state persistence. The frontend shows how user preferences and temporary shopping-cart data can be retained using browser local storage and session storage.

## Features

### Theme preference — local storage

The Home page provides a theme selector that switches between light and dark values. The selected value is saved under the `User-theme` key and restored when the page is initialized, so it remains available across reloads and browser restarts for the same site.

Use **Clear storage** on the Home page to clear the browser storage used by this application and reset the displayed theme to light.

### Shopping cart — session storage

The Cart page lets you enter items, add them to a cart, and clear the cart. The cart is saved under the `cartItems` key and loaded when the page is initialized. It remains available when the page is refreshed or revisited in the same tab, and is scoped to that tab's browsing session.

Use **Clear Cart** to empty the cart and save the empty list to session storage.

| Storage type | Example in this app | Lifetime |
| --- | --- | --- |
| Local storage | Theme preference (`User-theme`) | Persists for the site in the browser until cleared |
| Session storage | Cart items (`cartItems`) | Persists for the current tab's session |

Browser storage is client-side and scoped to the site's origin. The Home page's **Clear storage** action clears local and session storage for that origin, not only the two example keys.

## Technology

- Blazor WebAssembly frontend targeting .NET 9
- ASP.NET Core API targeting .NET 9
- Blazored.LocalStorage 4.5.0
- Blazored.SessionStorage 2.4.0
- Entity Framework Core SQL Server provider 9.0.10 configured in the API

## Run locally

The repository's `global.json` selects .NET SDK 10.0.404. From the repository root, restore and build the solution:

```powershell
dotnet restore FullStackSolution.sln
dotnet build FullStackSolution.sln
```

Run the frontend:

```powershell
dotnet run --project FrontEndApp\FrontEndApp.csproj
```

The Cart page is available at `/cart`. The API can be started separately:

```powershell
dotnet run --project ServerAPI\ServerAPI.csproj
```

The API currently exposes a root greeting endpoint. Its SQL Server and Entity Framework Core configuration provides a foundation for adding database-backed functionality.

## Author

- GitHub: [AndreBlankholm](https://github.com/AndreBlankholm)
- LinkedIn: [Andre Blankholm](https://www.linkedin.com/in/andre-blankholm-647118a9)

## Copyright

Copyright (c) 2026 Andre Blankholm. All rights reserved.
