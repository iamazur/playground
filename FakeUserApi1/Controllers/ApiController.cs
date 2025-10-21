using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Xml;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiController : ControllerBase
    {
        private readonly HttpClient httpClient = new HttpClient();

        [HttpGet("resource")]
        public async Task<IActionResult> GetResource(string url)
        {
            try
            {
                var response = await httpClient.GetStringAsync(url);
                return Ok(new { Content = response });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpPost("callback")]
        public async Task<IActionResult> HandleCallback([FromBody] WebhookRequest request)
        {
            try
            {
                var payload = System.Text.Json.JsonSerializer.Serialize(new { message = "webhook processed" });
                var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync(request.CallbackUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                return Ok(new { Status = "Webhook sent", Response = responseContent });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("media")]
        public async Task<IActionResult> GetMedia(string imageUrl)
        {
            try
            {
                var imageData = await httpClient.GetByteArrayAsync(imageUrl);
                return File(imageData, "image/jpeg");
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost("document")]
        public IActionResult ProcessDocument([FromBody] XmlRequest request)
        {
            try
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request.XmlContent);
                
                var result = xmlDoc.DocumentElement?.InnerText ?? "No content";
                return Ok(new { ParsedContent = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("resolve")]
        public async Task<IActionResult> ResolveAddress(string hostname)
        {
            try
            {
                var addresses = await System.Net.Dns.GetHostAddressesAsync(hostname);
                return Ok(new { Hostname = hostname, Addresses = addresses.Select(a => a.ToString()) });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class WebhookRequest
    {
        public string CallbackUrl { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
    }

    public class XmlRequest
    {
        public string XmlContent { get; set; } = string.Empty;
    }
}