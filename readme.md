# dotnet Core Cookies and Sessions Demo

This application demonstrates the use of cookies and sessions in .net to overcome statelessness.

## What is the statelessness problem?

HTTP is a stateless protocol, meaning each request to a web server is independent and the server doesn't retain information about previous requests from the same client. This creates a challenge when you need to remember user preferences or maintain user state across multiple page visits.

Without cookies or sessions, you would have no way to:
- Remember a user's login status
- Store user preferences (like theme colour)
- Track user activity across pages
- Maintain shopping cart items

Cookies and sessions are the two main solutions to overcome this statelessness limitation.

## Working with Cookies

### What are Cookies?

Cookies are small text files stored on the client's browser. They are sent with every HTTP request to the server, allowing the server to "remember" information about the client. Cookies are useful for:

- Storing user preferences that persist across browser sessions
- Tracking user behavior
- Persisting login information
- Storing non-sensitive data

In this demo, cookies are used to remember the user's selected colour preference.

### Assigning a Cookie

To set a cookie in ASP.NET Core, use the `Response.Cookies.Append()` method:

```csharp
public IActionResult Index(IFormCollection form)
{
    string newColour = form["pickedColour"].ToString() ?? "red";
    CookieOptions option = new CookieOptions();
    option.Expires = DateTime.Now.AddMinutes(10);
    Response.Cookies.Append("Colour", newColour, option);
    ViewData["myColour"] = newColour;
    return View();
}
```

Key points:
- `Response.Cookies.Append()` adds a cookie to the response
- `CookieOptions` allows you to set expiration, path, domain, and other properties
- `Expires` sets how long the cookie persists on the client

### Reading a Cookie

To retrieve a cookie value from the request, access it through `Request.Cookies`:

```csharp
[HttpGet]
public IActionResult Index()
{
    ViewData["myColour"] = Request.Cookies["Colour"] ?? "red";
    return View();
}
```

**Important:** Always use the null-coalescing operator (`??`) or check for null before using the cookie value, as `Request.Cookies["key"]` returns `null` if the cookie doesn't exist.

## Working with Sessions

### Configuring dotnet for Sessions

To use sessions in ASP.NET Core, you must configure them in `Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session support
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();  // Enable session middleware

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
```

Key configuration points:
- `builder.Services.AddSession()` registers session services
- `app.UseSession()` must be called before `app.UseAuthorization()` to enable the session middleware

### Creating a Session Variable

To set a session variable, use `HttpContext.Session.SetString()`:

```csharp
[HttpPost]
public IActionResult SessionDemo(IFormCollection form)
{
    string newName = form["myName"].ToString() ?? string.Empty;
    HttpContext.Session.SetString("Name", newName);
    ViewData["myName"] = newName;
    return View();
}
```

Notes:
- Session variables are stored server-side and associated with a unique session ID
- The session ID is stored in a cookie on the client
- You can set other types with `SetInt32()`, `Set()` for byte arrays, etc.

### Reading a Session Variable

To retrieve a session variable, use `HttpContext.Session.GetString()`:

```csharp
public IActionResult TestSession()
{
    if (HttpContext.Session.GetString("Name") == null)
    {
        ViewData["myName"] = "Not Set";
    }
    else
    {
        ViewData["myName"] = HttpContext.Session.GetString("Name");
    }
    return View();
}
```

To clear all session data:

```csharp
public IActionResult DeleteSession()
{
    HttpContext.Session.Clear();
    return Redirect("/Home/SessionDemo");
}
```

## Cookies vs Sessions

| Feature | Cookies | Sessions |
|---------|---------|----------|
| **Storage Location** | Client-side (browser) | Server-side |
| **Data Visibility** | Visible to user (can be inspected) | Hidden from user |
| **Security** | Less secure for sensitive data | More secure (data stored on server) |
| **Persistence** | Can persist across browser restarts | Lost when browser closes (default) |
| **Size Limit** | ~4KB per cookie | Limited only by server storage |
| **Performance** | Sent with every request | Session ID sent; data retrieved from server |
| **Use Case** | User preferences, non-sensitive data | Login info, sensitive user data |

**When to use Cookies:**
- Store user preferences (language, theme, colour)
- Non-sensitive information the client should remember
- Data that should persist across browser restarts

**When to use Sessions:**
- Secure authentication and login information
- Sensitive user data
- Server-side operations that require state tracking
- Data that should expire when the browser closes

