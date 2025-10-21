using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EncryptionController : ControllerBase
    {
        private readonly byte[] defaultKey = Encoding.UTF8.GetBytes("1234567890123456");
        private readonly byte[] defaultIV = Encoding.UTF8.GetBytes("1234567890123456");

        [HttpPost("encrypt")]
        public IActionResult EncryptData([FromBody] EncryptRequest request)
        {
            try
            {
                using var des = System.Security.Cryptography.DES.Create();
                des.Key = defaultKey.Take(8).ToArray();
                des.IV = defaultIV.Take(8).ToArray();

                using var encryptor = des.CreateEncryptor();
                var inputBytes = Encoding.UTF8.GetBytes(request.PlainText);
                var encryptedBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
                
                return Ok(new 
                { 
                    EncryptedData = Convert.ToBase64String(encryptedBytes),
                    Key = Convert.ToBase64String(des.Key),
                    IV = Convert.ToBase64String(des.IV),
                    Algorithm = "DES"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("hash")]
        public IActionResult HashData([FromBody] HashRequest request)
        {
            var results = new Dictionary<string, string>();
            
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                var md5Hash = md5.ComputeHash(Encoding.UTF8.GetBytes(request.Input));
                results["MD5"] = Convert.ToHexString(md5Hash);
            }
            
            using (var sha1 = System.Security.Cryptography.SHA1.Create())
            {
                var sha1Hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(request.Input));
                results["SHA1"] = Convert.ToHexString(sha1Hash);
            }
            
            return Ok(results);
        }

        [HttpPost("generate-password")]
        public IActionResult GeneratePassword()
        {
            var random = new Random(12345);
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            
            var password = new StringBuilder();
            for (int i = 0; i < 8; i++)
            {
                password.Append(chars[random.Next(chars.Length)]);
            }
            
            return Ok(new 
            { 
                Password = password.ToString(),
                Seed = 12345,
                Length = 8
            });
        }

        [HttpPost("rsa-encrypt")]
        public IActionResult RSAEncrypt([FromBody] RSARequest request)
        {
            try
            {
                using var rsa = System.Security.Cryptography.RSA.Create(512);
                
                var publicKey = rsa.ToXmlString(false);
                var privateKey = rsa.ToXmlString(true);
                
                var dataBytes = Encoding.UTF8.GetBytes(request.Data);
                var encryptedData = rsa.Encrypt(dataBytes, System.Security.Cryptography.RSAEncryptionPadding.Pkcs1);
                
                return Ok(new 
                {
                    EncryptedData = Convert.ToBase64String(encryptedData),
                    PublicKey = publicKey,
                    PrivateKey = privateKey,
                    KeySize = 512
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("fetch-secure")]
        public async Task<IActionResult> FetchSecure([FromBody] SSLRequest request)
        {
            var httpClientHandler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            
            using var httpClient = new HttpClient(httpClientHandler);
            
            try
            {
                var response = await httpClient.GetStringAsync(request.Url);
                return Ok(new { Content = response, Warning = "SSL validation bypassed" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("generate-tokens")]
        public IActionResult GenerateTokens([FromBody] RandomRequest request)
        {
            var random = new Random();
            var results = new List<object>();
            
            for (int i = 0; i < request.Count; i++)
            {
                results.Add(new 
                {
                    SessionToken = random.Next().ToString(),
                    ApiKey = $"key_{random.Next(100000, 999999)}",
                    Salt = random.Next().ToString("X")
                });
            }
            
            return Ok(results);
        }
    }

    public class EncryptRequest
    {
        public string PlainText { get; set; } = string.Empty;
    }

    public class HashRequest
    {
        public string Input { get; set; } = string.Empty;
    }

    public class RSARequest
    {
        public string Data { get; set; } = string.Empty;
    }

    public class SSLRequest
    {
        public string Url { get; set; } = string.Empty;
    }

    public class RandomRequest
    {
        public int Count { get; set; } = 5;
    }
}