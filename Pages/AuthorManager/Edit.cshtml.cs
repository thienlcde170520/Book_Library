using LibararyWebApplication.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace LibararyWebApplication.Pages.AuthorManager
{
    public class EditModel : PageModel
    {
        private readonly PrnContext _context;
        private HttpClient httpClient = new HttpClient();
        public EditModel(PrnContext context, HttpClient httpClient)
        {
            _context = context;
            this.httpClient = httpClient;
        }

        [BindProperty]
        public Author Author { get; set; }
        private string ApiBase => $"http://{HttpContext.Request.Host}/api/Authors";
        public string existing_token { get; set; }
        public string? Type { get; set; }  // Mặc định là user, có thể là admin hoặc staff

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            existing_token = Request.Headers.Authorization;
            if (existing_token == null)
            {
                existing_token = Request.Cookies["token"];
            }
            if (existing_token == null)
            {
                return Redirect($"/login?return_url={System.Web.HttpUtility.UrlEncode(HttpContext.Request.Path)}");
            }

            if (existing_token.StartsWith("Bearer "))
            {
                existing_token = existing_token.Substring("Bearer ".Length);
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(existing_token);

            var role = jwtToken.Claims.FirstOrDefault(c =>
                                c.Type == ClaimTypes.Role || c.Type == JwtRegisteredClaimNames.Jti)
                                ?.Value;

            // ✅ Lấy Role từ token
            Type = jwtToken.Claims.FirstOrDefault(c =>
                            c.Type == ClaimTypes.Role || c.Type == "role")
                            ?.Value;

            if (string.IsNullOrEmpty(role) || role != "admin")
            {
                return Unauthorized();
                //return Redirect($"/login?return_url={System.Web.HttpUtility.UrlEncode(HttpContext.Request.Path)}");
            }

            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", existing_token);

            var response = await httpClient.GetAsync($"{ApiBase}/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();
            //Author = JsonConvert.DeserializeObject<Author>(json);

            AuthorDTO authorDto = JsonConvert.DeserializeObject<AuthorDTO>(json);
            
            Author = new Author
            {
                Id = authorDto.Id,
                Name = authorDto.Name
            };

            if (Author == null)
            {
                return NotFound();
            }

            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }


            //using var httpClient = new HttpClient();

            existing_token = Request.Headers.Authorization;
            if (existing_token == null)
            {
                existing_token = Request.Cookies["token"];
            }
            if (existing_token == null)
            {
                return Redirect($"/login?return_url={System.Web.HttpUtility.UrlEncode(HttpContext.Request.Path)}");
            }

            if (existing_token.StartsWith("Bearer "))
            {
                existing_token = existing_token.Substring("Bearer ".Length);
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(existing_token);

            var role = jwtToken.Claims.FirstOrDefault(c =>
                                c.Type == ClaimTypes.Role || c.Type == JwtRegisteredClaimNames.Jti)
                                ?.Value;

            //if (string.IsNullOrEmpty(role) || role != "admin" || role != "staff")
            //{
            //    return Unauthorized();
            //    //return Redirect($"/login?return_url={System.Web.HttpUtility.UrlEncode(HttpContext.Request.Path)}");
            //}

            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", existing_token);

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(Author),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PutAsync($"{ApiBase}/{Author.Id}", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "❌ Không thể cập nhật nội quy.");
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
