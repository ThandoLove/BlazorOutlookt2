using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Services;
using SageX3OutlookInfrastructure.DependencyInjection;
using SageX3OutlookInfrastructure.Persistence;
using SageX3OutlookInfrastructure.SageX3;
using SageX3OutlookWeb1.Apiservices;
using SageX3OutlookWeb1.Components;
using SageX3OutlookWeb1.UserAuthentication;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVICES ---
builder.Services.AddDbContext<IntegrationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddInfrastructure(builder.Configuration);

// Add Antiforgery service explicitly
builder.Services.AddAntiforgery();

bool useMock = builder.Configuration.GetValue<bool>("UseMock");
if (useMock)
{
    builder.Services.AddScoped<IContactService, MockContactService>();
    builder.Services.AddScoped<IAuditService, MockAuditService>();
}
else
{
    builder.Services.AddScoped<IContactService, ContactService>();
    builder.Services.AddScoped<ILeadService, LeadService>();
    builder.Services.AddScoped<ITaskService, TaskService>();
    builder.Services.AddScoped<IKnowledgeService, KnowledgeService>();
    builder.Services.AddScoped<IAttachmentService, AttachmentService>();
    builder.Services.AddScoped<ISageX3Service, SageX3Service>();
    builder.Services.AddScoped<IAuditService, AuditService>();
    builder.Services.AddScoped<IOpportunityService, OpportunityService>();


}

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpClient<IApiClient, ApiClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5000"));

builder.Services.AddScoped<AuthenticationStateProvider, AuthStateProvider>();
builder.Services.AddAuthorizationCore();

var app = builder.Build();

// --- 2. MIDDLEWARE (ORDER IS CRITICAL) ---
if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
    app.UseExceptionHandler("/Error");

app.UseHttpsRedirection();
app.UseStaticFiles();

// REQUIRED: UseRouting must come before Antiforgery
app.UseRouting();

// REQUIRED: Add Antiforgery middleware here
app.UseAntiforgery();

// Security Header for Iframe
app.Use(async (context, next) => {
    context.Response.Headers.Append("Content-Security-Policy", "frame-ancestors 'self' https://outlook.office.com;");
    await next();
});

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.MapFallbackToFile("taskpane.html");

app.Run();
