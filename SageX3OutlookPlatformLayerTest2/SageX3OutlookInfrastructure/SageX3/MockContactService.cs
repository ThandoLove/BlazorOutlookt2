
using SageX3OutlookApplication.DTOs;
using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Requests.ContactsR;

namespace SageX3OutlookInfrastructure.SageX3;

public class MockContactService : IContactService
{
    private readonly List<ContactDto> _mockDatabase = new()
    {
        new ContactDto
        {
            Id = Guid.NewGuid(),
            FullName = "John Doe",
            Email = "john.doe@example.com",
            CompanyName = "Example Corp",
            ServerName = "SEED (Test Folder)",
            LastActivityDate = DateTime.Now.AddDays(-2)
        }
    };

    public async Task<ContactDto?> GetByEmailAsync(string email)
    {
        // Simulate a database delay
        await Task.Delay(500);
        return _mockDatabase.FirstOrDefault(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<List<ContactDto>> GetAllAsync() => await Task.FromResult(_mockDatabase);

    public async Task<bool> CreateContactAsync(ContactDto contact)
    {
        contact.Id = Guid.NewGuid();
        contact.LastActivityDate = DateTime.Now;
        _mockDatabase.Add(contact);
        return await Task.FromResult(true);
    }

    public Task<ContactDto> CreateAsync(CreateContactRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<ContactDto> UploadAsync(UploadContactRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<ContactDto> UpdateAsync(UpdateContactRequest request)
    {
        throw new NotImplementedException();
    }
}
