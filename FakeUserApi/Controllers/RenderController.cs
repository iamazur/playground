using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Xml;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RenderController : ControllerBase
    {
        [HttpGet("search-results")]
        public ContentResult SearchResults(string input)
        {
            var html = $@"
                <html>
                <body>
                    <h1>Search Results</h1>
                    <p>You searched for: {input}</p>
                    <p>No results found for your query.</p>
                </body>
                </html>";
            
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html"
            };
        }

        [HttpPost("comment")]
        public IActionResult SaveComment([FromBody] CommentRequest request)
        {
            var comments = new List<string> { request.Comment };
            
            var html = $@"
                <html>
                <body>
                    <h1>Comments</h1>
                    <div>
                        <p>Latest comment: {request.Comment}</p>
                    </div>
                </body>
                </html>";
            
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html"
            };
        }

        [HttpGet("welcome")]
        public ContentResult WelcomePage()
        {
            var html = @"
                <html>
                <head>
                    <script>
                        function displayWelcome() {
                            var name = new URLSearchParams(window.location.search).get('name');
                            document.getElementById('welcome').innerHTML = 'Welcome ' + name + '!';
                        }
                    </script>
                </head>
                <body onload='displayWelcome()'>
                    <h1>Welcome Page</h1>
                    <div id='welcome'></div>
                </body>
                </html>";
            
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html"
            };
        }

        [HttpPost("message")]
        public IActionResult ProcessMessage([FromBody] TemplateRequest request)
        {
            var template = $"Hello {{{{ user.name }}}}, your message: {request.Template}";
            
            var processed = template.Replace("{{ user.name }}", "TestUser");
            
            return Ok(new { ProcessedTemplate = processed });
        }
    }

    public class CommentRequest
    {
        public string Comment { get; set; } = string.Empty;
    }

    public class TemplateRequest
    {
        public string Template { get; set; } = string.Empty;
    }
}