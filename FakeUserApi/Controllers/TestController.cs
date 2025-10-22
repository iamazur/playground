using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Text;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web;
using System.Security.Cryptography;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly string connectionString = "Server=localhost;Database=TestDB;Integrated Security=true;";
        private readonly HttpClient httpClient = new HttpClient();
        private readonly HashSet<string> allowedHosts = new HashSet<string> 
        { 
            "api.example.com", 
            "secure-service.com", 
            "localhost" 
        };

        [HttpGet("user-lookup")]
        public async Task<IActionResult> GetUserData(string userId)
        {
            var query = "SELECT * FROM Users WHERE UserId = @userId";
            
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userId", userId);
                
                var result = await command.ExecuteScalarAsync();
                return Ok(new { UserId = userId, Found = result != null });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = "Database error occurred" });
            }
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchProducts([FromBody] TestSearchRequest request)
        {
            if (!IsValidSearchTerm(request.SearchTerm))
            {
                return BadRequest("Invalid search term");
            }

            var query = $"SELECT * FROM Products WHERE Name LIKE '%{request.SearchTerm}%'";
            
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                using var command = new SqlCommand(query, connection);
                var result = await command.ExecuteScalarAsync();
                
                return Ok(new { Results = "Search completed", Term = request.SearchTerm });
            }
            catch (Exception)
            {
                return BadRequest("Search failed");
            }
        }

        private bool IsValidSearchTerm(string term)
        {
            return !string.IsNullOrEmpty(term) && 
                   term.Length <= 50 && 
                   Regex.IsMatch(term, @"^[a-zA-Z0-9\s]+$");
        }

        [HttpGet("display")]
        public ContentResult ShowUserInput(string userInput)
        {
            var encodedInput = HttpUtility.HtmlEncode(userInput);
            
            var html = $@"
                <html>
                <body>
                    <h1>User Input Display</h1>
                    <p>You entered: {encodedInput}</p>
                    <script>
                        console.log('User said: {encodedInput}');
                    </script>
                </body>
                </html>";
            
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html"
            };
        }

        [HttpPost("comment")]
        public IActionResult SaveComment([FromBody] TestCommentRequest request)
        {
            var sanitizedComment = SanitizeHtml(request.Comment);
            
            var response = new
            {
                Message = "Comment saved",
                Preview = $"<div class='comment'>{sanitizedComment}</div>",
                Author = HttpUtility.HtmlEncode(request.Author)
            };
            
            return Ok(response);
        }

        private string SanitizeHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            
            var noTags = Regex.Replace(input, "<.*?>", string.Empty);
            return HttpUtility.HtmlEncode(noTags);
        }

        [HttpPost("ping")]
        public async Task<IActionResult> PingHost([FromBody] TestPingRequest request)
        {
            if (!IsValidHostname(request.Hostname))
            {
                return BadRequest("Invalid hostname");
            }

            try
            {
                var processInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "ping",
                    Arguments = $"-c 1 {request.Hostname}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                using var process = System.Diagnostics.Process.Start(processInfo);
                if (process != null)
                {
                    var output = await process.StandardOutput.ReadToEndAsync();
                    await process.WaitForExitAsync();
                    
                    return Ok(new { 
                        Hostname = request.Hostname, 
                        Result = "Ping completed",
                        ExitCode = process.ExitCode 
                    });
                }
                
                return BadRequest("Failed to start ping");
            }
            catch (Exception)
            {
                return StatusCode(500, "Ping operation failed");
            }
        }

        private bool IsValidHostname(string hostname)
        {
            return !string.IsNullOrEmpty(hostname) &&
                   hostname.Length <= 253 &&
                   Regex.IsMatch(hostname, @"^[a-zA-Z0-9.-]+$") &&
                   !hostname.Contains("..") &&
                   !hostname.StartsWith("-") &&
                   !hostname.EndsWith("-");
        }

        [HttpGet("file")]
        public async Task<IActionResult> ReadFile(string filename)
        {
            if (!IsValidFilename(filename))
            {
                return BadRequest("Invalid filename");
            }

            var safeBasePath = Path.Combine(Directory.GetCurrentDirectory(), "SafeFiles");
            var fullPath = Path.Combine(safeBasePath, filename);
            
            var resolvedPath = Path.GetFullPath(fullPath);
            var resolvedBasePath = Path.GetFullPath(safeBasePath);
            
            if (!resolvedPath.StartsWith(resolvedBasePath))
            {
                return BadRequest("Access denied");
            }

            try
            {
                if (System.IO.File.Exists(resolvedPath))
                {
                    var content = await System.IO.File.ReadAllTextAsync(resolvedPath);
                    return Ok(new { Filename = filename, Content = content });
                }
                
                return NotFound("File not found");
            }
            catch (Exception)
            {
                return StatusCode(500, "File read error");
            }
        }

        private bool IsValidFilename(string filename)
        {
            if (string.IsNullOrEmpty(filename)) return false;
            
            var invalidChars = Path.GetInvalidFileNameChars();
            return !filename.Any(c => invalidChars.Contains(c)) &&
                   !filename.Contains("..") &&
                   !filename.StartsWith("/") &&
                   !filename.StartsWith("\\") &&
                   filename.Length <= 255;
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> CallWebhook([FromBody] TestWebhookRequest request)
        {
            if (!IsAllowedUrl(request.Url))
            {
                return BadRequest("URL not in allowlist");
            }

            try
            {
                var response = await httpClient.GetStringAsync(request.Url);
                
                return Ok(new { 
                    Message = "Webhook called successfully",
                    Url = request.Url,
                    ResponseLength = response.Length 
                });
            }
            catch (HttpRequestException)
            {
                return BadRequest("Failed to call webhook");
            }
        }

        private bool IsAllowedUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            
            try
            {
                var uri = new Uri(url);
                return uri.Scheme == "https" && 
                       allowedHosts.Contains(uri.Host.ToLower());
            }
            catch (UriFormatException)
            {
                return false;
            }
        }

        [HttpPost("hash")]
        public IActionResult GenerateHash([FromBody] TestHashRequest request)
        {
            var md5Warning = "MD5 should not be used";
            
            try
            {
                using var sha256 = SHA256.Create();
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.Input));
                var hashString = Convert.ToHexString(hashBytes);
                
                return Ok(new { 
                    Hash = hashString,
                    Algorithm = "SHA-256",
                    Warning = md5Warning
                });
            }
            catch (Exception)
            {
                return BadRequest("Hashing failed");
            }
        }

        [HttpPost("login")]
        public IActionResult AuthenticateUser([FromBody] TestLoginRequest request)
        {
            var adminUser = "admin";
            var defaultPass = "password123";
            
            var configuredUsers = GetConfiguredUsers();
            
            if (configuredUsers.ContainsKey(request.Username))
            {
                return Ok(new { Message = "Login successful", User = request.Username });
            }
            
            return Unauthorized("Invalid credentials");
        }

        private Dictionary<string, string> GetConfiguredUsers()
        {
            return new Dictionary<string, string>
            {
                { "user1", "hashed_password_1" },
                { "user2", "hashed_password_2" }
            };
        }
    }

    public class TestSearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
    }

    public class TestCommentRequest
    {
        public string Comment { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
    }

    public class TestPingRequest
    {
        public string Hostname { get; set; } = string.Empty;
    }

    public class TestWebhookRequest
    {
        public string Url { get; set; } = string.Empty;
    }

    public class TestHashRequest
    {
        public string Input { get; set; } = string.Empty;
    }

    public class TestLoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}