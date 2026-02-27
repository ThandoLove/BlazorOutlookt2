using Microsoft.Extensions.Logging;
using SageX3OutlookApplication.DTOs;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Requests.AuditLogR;
using SageX3OutlookDomain.Entities;
using SageX3OutlookDomain.Enums;

namespace SageX3OutlookApplication.Services;

public class AuditService : IAuditService
{
    private readonly IAuditLogRepository _repository;
    private readonly ILogger<AuditService> _logger;

    public AuditService(IAuditLogRepository repository, ILogger<AuditService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<AuditLogDto> CreateAsync(CreateAuditLogRequest request, CancellationToken cancellationToken)
    {
        var entity = new ActivityLog
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            ActivityType = request.ActivityType,
            EntityName = request.EntityName,
            EntityId = request.EntityId,
            Description = request.Description ?? string.Empty,
            Timestamp = DateTime.UtcNow
        };

        await _repository.AddAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new AuditLogDto
        {
            Id = entity.Id,
            Description = entity.Description,
            Timestamp = entity.Timestamp
        };
    }

    public async Task LogAsync(Guid userId, ActivityType activityType, string entityName, Guid? entityId = null, string? description = null)
    {
        try
        {
            _logger.LogInformation("User {UserId} performed {ActivityType} on {EntityName} {EntityId}.", userId, activityType, entityName, entityId);

            var auditRecord = new ActivityLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ActivityType = activityType,
                EntityName = entityName,
                EntityId = entityId,
                Description = description ?? string.Empty,
                Timestamp = DateTime.UtcNow
            };

            await _repository.AddAsync(auditRecord);
            await _repository.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Critical failure in Audit Logging for user {UserId}", userId);
        }
    }

    public async Task<List<AuditLogDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entities = await _repository.GetAllAsync(cancellationToken);
        return entities.Select(e => new AuditLogDto { Id = e.Id, Description = e.Description, Timestamp = e.Timestamp }).ToList();
    }

    // FIXED: Implemented GetAllLogsAsync to return all records from the DB
    public async Task<List<AuditLogDto>> GetAllLogsAsync()
    {
        var entities = await _repository.GetAllAsync();
        return entities.Select(e => new AuditLogDto
        {
            Id = e.Id,
            Description = e.Description,
            Timestamp = e.Timestamp
        }).ToList();
    }

    // FIXED: Implemented LogActionAsync to map string-based logs to your ActivityLog entity
    public async Task LogActionAsync(string action, string details, string user)
    {
        var auditRecord = new ActivityLog
        {
            Id = Guid.NewGuid(),
            ActivityType = ActivityType.Other, // Defaulting to Other as it's a string input
            EntityName = action,
            Description = $"User: {user} | Details: {details}",
            Timestamp = DateTime.UtcNow
        };

        await _repository.AddAsync(auditRecord);
        await _repository.SaveChangesAsync();
    }
}
