using Domain.Abstractions;

namespace Domain.Entities;
public class Warehouse : AuditableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Address { get; private set; }
    public string? City { get; private set; }
    public string? Province { get; private set; }
    public string? Country { get; private set; }
    public string? PostalCode { get; private set; }
    public string? ContactName { get; private set; }
    public string? ContactPhone { get; private set; }
    public string? ContactEmail { get; private set; }
    public bool IsPrimary { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Warehouse() { } // For EF Core

    public Warehouse(string code, string name)
    {
        Id = Guid.NewGuid();
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public void UpdateInfo(string name, string? description, string? address,
                           string? city, string? province, string? country,
                           string? postalCode, string? contactName,
                           string? contactPhone, string? contactEmail,
                           Guid? updatedBy = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        Address = address;
        City = city;
        Province = province;
        Country = country;
        PostalCode = postalCode;
        ContactName = contactName;
        ContactPhone = contactPhone;
        ContactEmail = contactEmail;
    }

    public void SetAsPrimary()
    {
        IsPrimary = true;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
