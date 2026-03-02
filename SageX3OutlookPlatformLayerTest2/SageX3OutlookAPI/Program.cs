using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore; // Required for DbContext
using Microsoft.IdentityModel.Tokens;
using SageX3OutlookAPI.AuthorisationPolicies;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Services;
using SageX3OutlookDomain.Persistence.Repositories;
using SageX3OutlookInfrastructure.Caching;
using SageX3OutlookInfrastructure.DependencyInjection;
using SageX3OutlookInfrastructure.ERP_Authentication;
using SageX3OutlookInfrastructure.Persistence; // Required for IntegrationDbContext
using SageX3OutlookInfrastructure.Persistence.Repositories; // Required for Repositories

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Database Context (FIXES the "Unable to resolve IntegrationDbContext" error)
builder.Services.AddDbContext<IntegrationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. CORS
builder.Services.AddCors(o => o.AddPolicy("AllowTaskpane", p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// 4. Register Repositories (FIXES the Repository resolution errors from your screenshot)
builder.Services.AddScoped<ILeadRepository, LeadRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAttachmentRepository, AttachmentRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IWorkFlowRepository, WorkflowRepository>();
builder.Services.AddScoped<IEmailRepository, EmailRepository>();
builder.Services.AddScoped<IAutoLinkRepository, AutoLinkRepository>();

// 5. INJECTED Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// HttpClient Registration
builder.Services.AddHttpClient<ISageAuthService, SageAuthService>(client =>
{
    var baseUrl = builder.Configuration["SageX3:BaseUrl"] ?? "https://your-sage-server.com";
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddScoped<ITokenCacheService, DistributedTokenCacheService>();

// 6. Application Services
builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IKnowledgeService, KnowledgeService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IOpportunityService, OpportunityService>();
builder.Services.AddScoped<IWorkFlowService, WorkflowService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAutoLinkService, AutoLinkService>();
builder.Services.AddScoped<ISageX3Service, SageX3Service>();
builder.Services.AddScoped<ISecurityFilterService, SecurityFilterService>();
builder.Services.AddScoped<SageX3OutlookApplication.BusinessRules.RoleBasedFilterRule>();



// 7. Auth & Security
builder.Services.AddAuthorization(options => PolicyConfiguration.Configure(options));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { options.TokenValidationParameters = new TokenValidationParameters(); });

var app = builder.Build();

// 8. Middleware Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors("AllowTaskpane");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
