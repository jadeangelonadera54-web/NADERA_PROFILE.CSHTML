using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NADERA_PROFILE.CSHTML.Models;
using NADERA_PROFILE.CSHTML.Services;

namespace NADERA_PROFILE.CSHTML.Pages;

public class IndexModel : PageModel
{
    private readonly IProfileService _profileService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(IProfileService profileService, ILogger<IndexModel> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    public DeveloperProfile Profile { get; private set; } = default!;

    [BindProperty]
    public ContactInputModel Contact { get; set; } = new();

    [TempData]
    public string? ContactSuccessMessage { get; set; }

    public void OnGet()
    {
        Profile = _profileService.GetProfile();
    }

    public IActionResult OnPostContact()
    {
        Profile = _profileService.GetProfile();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _logger.LogInformation(
            "Portfolio inquiry received from {Name} ({Email}) — Subject: {Subject}",
            Contact.Name,
            Contact.Email,
            Contact.Subject);

        ContactSuccessMessage = $"Message received, {Contact.Name}. Thank you for reaching out — I'll respond shortly.";
        return RedirectToPage("/Index", pageHandler: null, routeValues: null, fragment: "contact");
    }
}
