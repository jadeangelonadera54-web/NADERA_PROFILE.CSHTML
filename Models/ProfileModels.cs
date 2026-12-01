using System.ComponentModel.DataAnnotations;

namespace NADERA_PROFILE.CSHTML.Models;

public sealed record DeveloperProfile(
    string FullName,
    string Handle,
    string Role,
    string Location,
    string Availability,
    string Headline,
    string Summary,
    string Email,
    string GitHubUrl,
    string LinkedInUrl,
    string AvatarPath,
    IReadOnlyList<MetricItem> Metrics,
    IReadOnlyList<SkillGroup> SkillGroups,
    IReadOnlyList<ProjectItem> Projects,
    IReadOnlyList<ExperienceItem> Timeline
);

public sealed record MetricItem(string Value, string Label);

public sealed record SkillGroup(string Category, string Code, IReadOnlyList<string> Items);

public sealed record ProjectItem(
    string Title,
    string Category,
    string Year,
    string Summary,
    IReadOnlyList<string> Stack,
    string? LiveUrl = null,
    string? RepoUrl = null
);

public sealed record ExperienceItem(
    string Period,
    string Role,
    string Organization,
    string Description
);

public sealed class ContactInputModel
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select or enter a subject.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Subject must be at least 3 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please write a short message.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Message must be at least 10 characters.")]
    public string Message { get; set; } = string.Empty;
}
