using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PortfolioSite.Pages
{
    public class IndexModel : PageModel
    {
        private const string DataFolder = "Data";
        private const string MessagesFile = "messages.json";

        [BindProperty]
        public ContactFormModel ContactInput { get; set; } = new ContactFormModel();

        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
            // page load
        }

        public async Task<IActionResult> OnPostContactAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var entry = new ContactMessage
            {
                Name = ContactInput.Name,
                Email = ContactInput.Email,
                Message = ContactInput.Message,
                Timestamp = DateTime.UtcNow
            };

            var root = Directory.GetCurrentDirectory();
            var dataDir = Path.Combine(root, DataFolder);
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);

            var filePath = Path.Combine(dataDir, MessagesFile);

            List<ContactMessage> messages = new();

            if (System.IO.File.Exists(filePath))
            {
                var json = await System.IO.File.ReadAllTextAsync(filePath);
                var existing = JsonSerializer.Deserialize<List<ContactMessage>>(json);
                if (existing != null)
                    messages = existing;
            }

            messages.Add(entry);

            var options = new JsonSerializerOptions { WriteIndented = true };
            await System.IO.File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(messages, options));

            SuccessMessage = "✅ Your message was saved successfully!";
            ModelState.Clear();
            ContactInput = new ContactFormModel();

            return Page();
        }
    }

    public class ContactFormModel
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Message { get; set; }
    }

    public class ContactMessage : ContactFormModel
    {
        public DateTime Timestamp { get; set; }
    }
}
