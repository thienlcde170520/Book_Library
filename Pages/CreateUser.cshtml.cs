using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace LibararyWebApplication.Pages
{
    public class CreateUserModel : PageModel
    {
        [BindProperty]
        public User NewUser { get; set; } = new();

        private readonly HttpClient _httpClient;
        private string ApiBase => $"http://{HttpContext.Request.Host}/api/Users";

        public CreateUserModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var token = Request.Cookies["token"];
            if (string.IsNullOrEmpty(token))
            {
                return Redirect($"/login?return_url={System.Web.HttpUtility.UrlEncode(HttpContext.Request.Path)}");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var jsonContent = JsonConvert.SerializeObject(NewUser);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(ApiBase, content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/UserAdmin");
            }

            ModelState.AddModelError(string.Empty, "Failed to create user.");
            return Page();
        }
    }
}
