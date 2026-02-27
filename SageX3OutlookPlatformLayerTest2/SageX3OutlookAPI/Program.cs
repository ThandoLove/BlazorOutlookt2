using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Services;
using SageX3OutlookInfrastructure.DependencyInjection;
using SageX3OutlookAPI.AuthorisationPolicies;
using SageX3OutlookInfrastructure.Caching;// Added for ITokenCacheService and DistributedTokenCacheService
using SageX3OutlookInfrastructure.ERP_Authentication; // Added for SageAuthService

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. CORS
builder.Services.AddCors(o => o.AddPolicy("AllowTaskpane", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// 3. INJECTED Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// FIX: Register SageAuthService as a Typed HttpClient to resolve null reference warnings
builder.Services.AddHttpClient<ISageAuthService, SageAuthService>(client =>
{
    var baseUrl = builder.Configuration["SageX3:BaseUrl"] ?? "https://your-sage-server.com";
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// FIX: Register the Token Cache Service (Replace 'TokenCacheService' with your actual implementation class)
builder.Services.AddScoped<ITokenCacheService, DistributedTokenCacheService>();

// 4. Application Services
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

// 5. Auth & Security
builder.Services.AddAuthorization(options => PolicyConfiguration.Configure(options));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { options.TokenValidationParameters = new TokenValidationParameters(); });

var app = builder.Build();

// 6. Middleware Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors("AllowTaskpane");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
