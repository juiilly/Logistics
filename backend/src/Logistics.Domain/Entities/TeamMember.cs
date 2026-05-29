namespace Logistics.Domain.Entities;

public sealed class TeamMember
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string> Emails { get; set; } = [];
    public List<string> Contacts { get; set; } = [];
    public List<string> Addresses { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

