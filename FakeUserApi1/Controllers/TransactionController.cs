using Microsoft.AspNetCore.Mvc;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        [HttpPost("transfer-money")]
        public IActionResult TransferMoney([FromBody] CsrfTransferRequest request)
        {
            var transferId = Guid.NewGuid().ToString();
            
            return Ok(new 
            { 
                TransferId = transferId,
                Message = $"Transferred ${request.Amount} from account {request.FromAccount} to {request.ToAccount}",
                Timestamp = DateTime.UtcNow
            });
        }

        [HttpPost("change-password")]
        public IActionResult ChangePassword([FromBody] PasswordChangeRequest request)
        {
            return Ok(new { Message = "Password changed successfully" });
        }

        [HttpPost("delete-account")]
        public IActionResult DeleteAccount([FromBody] DeleteAccountRequest request)
        {
            return Ok(new { Message = $"Account {request.AccountId} has been deleted" });
        }

        [HttpGet("form")]
        public ContentResult GetTransferForm()
        {
            var html = @"
                <html>
                <body>
                    <h2>Money Transfer Form</h2>
                    <form action='/api/transaction/transfer-money' method='post'>
                        <input type='text' name='fromAccount' placeholder='From Account' required />
                        <input type='text' name='toAccount' placeholder='To Account' required />
                        <input type='number' name='amount' placeholder='Amount' required />
                        <button type='submit'>Transfer Money</button>
                    </form>
                </body>
                </html>";
            
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html"
            };
        }

        [HttpPost("admin-action")]
        public IActionResult AdminAction([FromBody] AdminRequest request)
        {
            var userRole = Request.Headers["X-User-Role"].FirstOrDefault();
            
            if (userRole == "admin")
            {
                return Ok(new { Message = $"Admin action '{request.Action}' executed successfully" });
            }
            
            return Forbid();
        }
    }

    public class CsrfTransferRequest
    {
        public string FromAccount { get; set; } = string.Empty;
        public string ToAccount { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class PasswordChangeRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    public class DeleteAccountRequest
    {
        public string AccountId { get; set; } = string.Empty;
        public string Confirmation { get; set; } = string.Empty;
    }

    public class AdminRequest
    {
        public string Action { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
    }
}