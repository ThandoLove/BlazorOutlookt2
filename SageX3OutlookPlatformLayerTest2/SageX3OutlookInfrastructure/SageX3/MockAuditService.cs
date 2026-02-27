using SageX3OutlookApplication.DTOs;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Requests.AuditLogR;
using SageX3OutlookDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SageX3OutlookInfrastructure.SageX3;

public class MockAuditService : IAuditService
{
    private static readonly List<AuditLogDto> _logs = new()
    {
        new AuditLogDto { Action = "System Login", Details = "Add-in initialized", Timestamp = DateTime.Now.AddHours(-1), User = "System" }
    };

    // FIXED: Added the third 'user' parameter to match the Interface
    public async Task LogActionAsync(string action, string details, string user)
    {
        _logs.Insert(0, new AuditLogDto
        {
            Action = action,
            Details = details,
            User = user,
            Timestamp = DateTime.UtcNow
        });
        await Task.CompletedTask;
    }

    public async Task<List<AuditLogDto>> GetAllLogsAsync()
    {
        return await Task.FromResult(_logs);
    }

    // FIXED: Simplified these to prevent crashes during testing
    public async Task<List<AuditLogDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(_logs);
    }

    public async Task<AuditLogDto> CreateAsync(CreateAuditLogRequest request, CancellationToken cancellationToken = default)
    {
        var log = new AuditLogDto { Action = "CREATE", Details = "Manual Entry", Timestamp = DateTime.UtcNow };
        _logs.Insert(0, log);
        return await Task.FromResult(log);
    }

    public async Task LogAsync(Guid userId, ActivityType activityType, string entityName, Guid? entityId = null, string? description = null)
    {
        await LogActionAsync(activityType.ToString(), $"{entityName}: {description}", userId.ToString());
    }
}

