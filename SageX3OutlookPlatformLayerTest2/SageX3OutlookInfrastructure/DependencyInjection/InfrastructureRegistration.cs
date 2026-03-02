using Microsoft.Extensions.Configuration; // 1. Added for IConfiguration
using Microsoft.Extensions.DependencyInjection;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Services;
using SageX3OutlookDomain.Persistence.Repositories;
using SageX3OutlookInfrastructure.Caching;
using SageX3OutlookInfrastructure.ERP_Authentication;
using SageX3OutlookInfrastructure.Persistence.Repositories;
using SageX3OutlookInfrastructure.SageX3;
using System.Reflection;

namespace SageX3OutlookInfrastructure.DependencyInjection;

public static class InfrastructureRegistration
{
    // 2. Added IConfiguration configuration here
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 3. The Switch: Checks your appsettings.json for "ErpSettings:UseMock"
        var useMock = configuration.GetValue<bool>("ErpSettings:UseMock");

        if (useMock)
        {
            // --- 🛠️ MOCK INJECTIONS (For Testing) ---
            services.AddScoped<ISageAuthService, MockSageAuthService>();
            services.AddScoped<ISageX3Client, MockSageX3Client>();

            // Note: If you want mock repositories, add them here too
            services.AddScoped<ILeadRepository, LeadRepository>();
        }
        else
        {
            // --- 🚀 REAL INJECTIONS (Production) ---
            services.AddScoped<ISageAuthService, SageAuthService>();
            services.AddScoped<ISageX3Client, SageX3Client>();

            services.AddScoped<ILeadRepository, LeadRepository>();
        }

        // --- COMMON SERVICES (Always the same) ---
        services.AddSingleton<ITokenCacheService, DistributedTokenCacheService>();
        services.AddScoped<IAuditLogRepository, AuditRepository>();
        services.AddScoped<IOpportunityRepository, OpportunityRepository>();
        services.AddScoped<IKnowledgeRepository, KnowledgeRepository>();
    
        services.AddScoped<IWorkFlowRepository, WorkflowRepository>();
        services.AddScoped<IEmailRepository, EmailRepository>();
        services.AddScoped<IAutoLinkRepository, AutoLinkRepository>();
       
        services.AddScoped<IAttachmentRepository, AttachmentRepository>(); // AttachmentRepository.cs
        services.AddScoped<IAutoLinkRepository, AutoLinkRepository>();     // AutoLinkRepository.cs
        services.AddScoped<IContactRepository, ContactRepository>();       // ContactRepository.cs
        services.AddScoped<IEmailRepository, EmailRepository>();           // EmailRepository.cs
        services.AddScoped<ITaskRepository, TaskRepository>();             // TaskRepository.cs
        services.AddScoped<IUserRepository, UserRepository>();             // UserRepository.cs
        services.AddScoped<IWorkFlowRepository, WorkflowRepository>();     // WorkflowRepository.cs



        return services;
    }
}
