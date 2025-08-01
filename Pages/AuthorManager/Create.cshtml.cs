using LibararyWebApplication.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace LibararyWebApplication.Pages.AuthorManager
{
    public class CreateModel : PageModel
    {
        private readonly PrnContext _context;
        private readonly HttpClient _httpClient;

        public CreateModel(PrnContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }
        [BindProperty]
        public Author author { get; set; } = default!;
        public string? Type { get; set; } // Role of the user
        public async Task<IActionResult> OnGetAsync()
        {
            var token = GetTokenFromRequest();
            if (token == null) return Redirect("/login");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);


            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = GetTokenFromRequest();
            if (token == null) return Redirect("/login");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var apiEndpoint = $"http://{HttpContext.Request.Host}/api/Authors";

            var dto = new AuthorDTO
            {
                Name = author.Name
            };

            var response = await _httpClient.PostAsJsonAsync(apiEndpoint, dto);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("./Index");
            }

            ModelState.AddModelError(string.Empty, "Lỗi khi tạo sách qua API.");
            return Page();
        }
        private string? GetTokenFromRequest()
        {
            string? token = Request.Headers.Authorization;
            if (string.IsNullOrEmpty(token))
                token = Request.Cookies["token"];

            if (string.IsNullOrEmpty(token)) return null;

            if (token.StartsWith("Bearer "))
                token = token.Substring("Bearer ".Length);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var username = jwtToken.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Name || c.Type == JwtRegisteredClaimNames.Sub)?.Value;

            // ✅ Lấy Role từ token
            Type = jwtToken.Claims.FirstOrDefault(c =>
                            c.Type == ClaimTypes.Role || c.Type == "role")
                            ?.Value;
            return string.IsNullOrEmpty(username) ? null : token;
        }
    }
}
