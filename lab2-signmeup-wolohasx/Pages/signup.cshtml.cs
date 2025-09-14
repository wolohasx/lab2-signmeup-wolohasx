using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

//AI was used to move and modify code from Index.cshtml.cs that should've been here and to write BindProperties but was modified before use.

namespace lab2_signmeup_wolohasx.Pages
{
    public class SignupModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string GuestName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please select a year")]
        public string Year { get; set; } = string.Empty;

        [BindProperty]
        public string? Major { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "RSVP Required")]
        public string RSVP { get; set; } = string.Empty;

        [BindProperty]
        public string? Size { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ViewData["SuccessMessage"] = $"Thank you {GuestName}! You are signed up! Get excited.";
            return Page();
        }
    }
}
