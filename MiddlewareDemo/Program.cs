var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

/* 🔐 Enforce HTTPS */
app.UseHttpsRedirection();

/* 🧾 Logging Middleware */
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"Response Status: {context.Response.StatusCode}");
});

/* 🛑 Global Error Handling */
app.UseExceptionHandler("/error.html");

/* 📁 Serve Static Files */
app.UseStaticFiles();

/* 🛡 Content Security Policy */
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Content-Security-Policy","default-src 'self'; script-src 'self'; style-src 'self'");
    await next();
});

app.Run();
