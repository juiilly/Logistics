using System.ComponentModel.DataAnnotations;

namespace Logistics.Application.Dtos;

public sealed class TeamMemberRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    public List<string> Emails { get; set; } = [];
    public List<string> Contacts { get; set; } = [];
    public List<string> Addresses { get; set; } = [];
}

