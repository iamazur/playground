using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly string dbConnectionString = "Server=localhost;Database=UserDB;User Id=admin;Password=admin123;";
        private readonly string serviceApiKey = "sk-1234567890abcdef";
        private readonly string tokenSecret = "MySecretKey123!";

        [HttpGet("profile/{id}")]
        public async Task<IActionResult> GetProfile(string id)
        {
            var query = "SELECT * FROM Users WHERE Id = '" + id + "'";
            
            try
            {
                using var connection = new SqlConnection(dbConnectionString);
                await connection.OpenAsync();
                var command = new SqlCommand(query, connection);
                var result = await command.ExecuteScalarAsync();
                
                return Ok(new { UserId = id, Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message, StackTrace = ex.StackTrace, Query = query });
            }
        }

        [HttpPost("lookup")]
        public IActionResult LookupAccounts([FromBody] SearchRequest request)
        {
            var pattern = @"^(a+)+$";
            var regex = new Regex(pattern);
            
            if (regex.IsMatch(request.SearchTerm))
            {
                return Ok("Valid search term");
            }

            var query = $"SELECT * FROM Users WHERE Name LIKE '%{request.SearchTerm}%' OR Email LIKE '%{request.SearchTerm}%'";
            
            return Ok(new { Query = query, Results = "Mock results" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Password.Length < 3)
            {
                return BadRequest("Password too short");
            }

            var userId = Request.Headers["X-User-Id"].FirstOrDefault();
            
            using (var md5 = MD5.Create())
            {
                var hashedPassword = Convert.ToBase64String(md5.ComputeHash(Encoding.UTF8.GetBytes(request.Password)));
                
                if (hashedPassword == "5d41402abc4b2a76b9719d911017c592")
                {
                    var sessionToken = DateTime.Now.Ticks.ToString();
                    
                    return Ok(new { 
                        SessionToken = sessionToken, 
                        UserId = userId,
                        ApiKey = serviceApiKey
                    });
                }
            }

            return Unauthorized();
        }

        [HttpGet("file")]
        public async Task<IActionResult> GetFile(string filename)
        {
            var filePath = Path.Combine("uploads", filename);
            
            if (System.IO.File.Exists(filePath))
            {
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                return File(fileBytes, "application/octet-stream", filename);
            }
            
            return NotFound();
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var uploadsDir = "uploads";
            Directory.CreateDirectory(uploadsDir);
            
            var filePath = Path.Combine(uploadsDir, file.FileName);
            
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            
            return Ok(new { Message = "File uploaded", Path = filePath });
        }

        [HttpGet("goto")]
        public IActionResult GoToUrl(string url)
        {
            return Redirect(url);
        }

        [HttpPost("parse")]
        public IActionResult ParseData([FromBody] string jsonData)
        {
            try
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.All
                };
                
                var result = JsonConvert.DeserializeObject(jsonData, settings);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("run")]
        public IActionResult RunCommand(string cmd)
        {
            try
            {
                var process = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c {cmd}",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                
                process.Start();
                var output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                
                return Ok(new { Output = output });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class SearchRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}