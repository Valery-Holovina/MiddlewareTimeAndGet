var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();
app.UseStaticFiles();

app.UseMiddleware<TimingMiddleware>();

app.MapGet("/", async context =>{
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync("<h1>Hello World</h1>");
});

app.MapGet("/about", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync("<h3>This is my homework!</h3>");
    
});


app.MapGet("/data", async context =>
{
   context.Response.ContentType = "application/json"; 
   var json = await File.ReadAllTextAsync("wwwroot/data.json");

   await context.Response.WriteAsync(json);

});


app.MapGet("/datah", async context =>
{
   context.Response.ContentType = "text/html";
   var html = await File.ReadAllTextAsync("wwwroot/website.html");

   await context.Response.WriteAsync(html); 
});


app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
