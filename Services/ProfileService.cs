using NADERA_PROFILE.CSHTML.Models;

namespace NADERA_PROFILE.CSHTML.Services;

public interface IProfileService
{
    DeveloperProfile GetProfile();
}

public sealed class ProfileService : IProfileService
{
    public DeveloperProfile GetProfile() => new(
        FullName: "Jade Angelo Nadera",
        Handle: "jadeangelo.nadera",
        Role: "Full-Stack .NET & UI Engineer",
        Location: "Philippines (UTC+8)",
        Availability: "Open to opportunities & collaborations",
        Headline: "Engineering resilient backends and sharp, intentional interfaces.",
        Summary: "I build web applications with ASP.NET Core, clean domain architecture, and disciplined front-end craft—focused on speed, clarity, and maintainability.",
        Email: "nadera@example.com",
        GitHubUrl: "https://github.com/jadeangelonadera54-web",
        LinkedInUrl: "https://linkedin.com/",
        AvatarPath: "/images/profile.jpg",
        Metrics:
        [
            new("ASP.NET Core", "Primary Stack"),
            new("Razor + C#", "Server-Rendered UI"),
            new("Clean Arch", "Backend Pattern"),
            new("UTC+8", "Manila Timezone")
        ],
        SkillGroups:
        [
            new("Backend & Runtime", "01", ["C# / .NET", "ASP.NET Core Razor Pages", "Web API & REST", "Entity Framework Core", "SQL Server / SQLite"]),
            new("Frontend & Motion", "02", ["HTML5 & Semantic Markup", "Modern CSS / Grid / Flex", "JavaScript (ES6+)", "Bootstrap 5", "CSS & Intersection Motion"]),
            new("Engineering Practice", "03", ["MVC & MVVM Patterns", "Dependency Injection", "Git & GitHub Workflow", "Responsive Accessibility", "Visual Studio / Rider"])
        ],
        Projects:
        [
            new(
                Title: "Identity & Profile Portal",
                Category: "Web",
                Year: "2026",
                Summary: "Server-rendered ASP.NET Core Razor Pages portfolio with typed view models, dependency-injected profile services, and validated contact handling.",
                Stack: ["ASP.NET Core", "Razor Pages", "C#", "CSS Motion"],
                LiveUrl: "#top",
                RepoUrl: "https://github.com/jadeangelonadera54-web"
            ),
            new(
                Title: "Campus Task & Grade Ledger",
                Category: "Systems",
                Year: "2025",
                Summary: "Structured academic workflow tracker featuring role-based views, relational persistence, and fast server-side filtering.",
                Stack: ["C#", "EF Core", "SQL Server", "Bootstrap"],
                LiveUrl: null,
                RepoUrl: "https://github.com/jadeangelonadera54-web"
            ),
            new(
                Title: "Crimson Design System",
                Category: "UI",
                Year: "2025",
                Summary: "High-contrast dark-mode component kit built around obsidian surfaces, 1px hairline borders, and accessible crimson interactive states.",
                Stack: ["CSS Variables", "Vanilla JS", "Typography", "A11y"],
                LiveUrl: null,
                RepoUrl: "https://github.com/jadeangelonadera54-web"
            )
        ],
        Timeline:
        [
            new("2025 — Present", "ASP.NET Core & Full-Stack Development", "Academic & Independent Projects", "Designing Razor Pages applications with clean separation between PageModels, domain services, and responsive UI."),
            new("2024 — 2025", "UI Engineering & Interactive Web", "Frontend Craft", "Focused on typographic hierarchy, dark-theme contrast, and lightweight GPU-composited motion without heavy framework bloat."),
            new("2023 — 2024", "Foundations in C# & Databases", "Core Computer Science", "Built console, desktop, and relational database systems emphasizing data integrity and maintainable code.")
        ]
    );
}
