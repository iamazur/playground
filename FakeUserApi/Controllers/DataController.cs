using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        [HttpPost("process-input")]
        public IActionResult ProcessInput([FromBody] UserInput input)
        {
            return Ok(new 
            { 
                Message = $"Hello {input.Name}, your age is {input.Age}",
                Email = input.Email,
                RawInput = input
            });
        }

        [HttpPost("buffer-test")]
        public IActionResult BufferTest([FromBody] BufferInput input)
        {
            var buffer = new char[10];
            
            try
            {
                for (int i = 0; i < input.Data.Length; i++)
                {
                    buffer[i] = input.Data[i];
                }
                
                return Ok(new { ProcessedData = new string(buffer) });
            }
            catch (IndexOutOfRangeException)
            {
                return Ok(new { Error = "Buffer overflow detected", OriginalData = input.Data });
            }
        }

        [HttpPost("math-operation")]
        public IActionResult MathOperation([FromBody] MathInput input)
        {
            try
            {
                var result = checked(input.Value1 * input.Value2);
                return Ok(new { Result = result });
            }
            catch (OverflowException)
            {
                var uncheckedResult = unchecked(input.Value1 * input.Value2);
                return Ok(new 
                { 
                    Result = uncheckedResult, 
                    Warning = "Overflow occurred",
                    OriginalValues = new { input.Value1, input.Value2 }
                });
            }
        }

        [HttpPost("format-data")]
        public IActionResult FormatData([FromBody] FormatInput input)
        {
            try
            {
                var result = string.Format(input.FormatString, input.Arguments);
                return Ok(new { FormattedString = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message, Input = input });
            }
        }

        [HttpPost("create-user")]
        public IActionResult CreateUser([FromBody] object userData)
        {
            var userRecord = new 
            {
                Id = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                Role = "admin",
                IsActive = true,
                UserData = userData
            };
            
            return Ok(userRecord);
        }

        [HttpGet("get-file")]
        public IActionResult GetFile(string file)
        {
            var basePath = @"C:\temp\safe_files\";
            var fullPath = Path.Combine(basePath, file);
            
            try
            {
                if (System.IO.File.Exists(fullPath))
                {
                    var content = System.IO.File.ReadAllText(fullPath);
                    return Ok(new { FileName = file, Content = content, FullPath = fullPath });
                }
                
                return NotFound(new { Message = "File not found", RequestedPath = fullPath });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message, Path = fullPath });
            }
        }

        [HttpPost("directory-search")]
        public IActionResult DirectorySearch([FromBody] SearchInput input)
        {
            var ldapFilter = $"(&(objectClass=user)(cn={input.SearchTerm}))";
            
            var searchResult = new 
            {
                Filter = ldapFilter,
                Results = new[]
                {
                    new { CN = "John Doe", Email = "john@company.com" },
                    new { CN = "Jane Smith", Email = "jane@company.com" }
                }
            };
            
            return Ok(searchResult);
        }

        [HttpPost("xml-search")]
        public IActionResult XmlSearch([FromBody] SearchInput input)
        {
            var xpath = $"//user[username='{input.SearchTerm}']";
            
            return Ok(new 
            { 
                XPathQuery = xpath,
                Message = "XPath query executed",
                SimulatedResult = "User data would be returned here"
            });
        }

        [HttpPost("send-email")]
        public IActionResult SendEmail([FromBody] EmailInput input)
        {
            var emailHeaders = $"To: {input.To}\r\nSubject: {input.Subject}\r\nFrom: noreply@example.com";
            
            return Ok(new 
            { 
                Headers = emailHeaders,
                Body = input.Body,
                Message = "Email would be sent with these headers"
            });
        }
    }

    public class UserInput
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
    }

    public class BufferInput
    {
        public string Data { get; set; } = string.Empty;
    }

    public class MathInput
    {
        public long Value1 { get; set; }
        public long Value2 { get; set; }
    }

    public class FormatInput
    {
        public string FormatString { get; set; } = string.Empty;
        public object[] Arguments { get; set; } = Array.Empty<object>();
    }

    public class SearchInput
    {
        public string SearchTerm { get; set; } = string.Empty;
    }

    public class EmailInput
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}