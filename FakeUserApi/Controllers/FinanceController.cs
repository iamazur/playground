using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace FakeUserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinanceController : ControllerBase
    {
        private static Dictionary<string, decimal> userBalances = new Dictionary<string, decimal>
        {
            { "user1", 1000.00m },
            { "user2", 500.00m },
            { "user3", 250.00m }
        };

        private static List<string> processedTransactions = new List<string>();

        [HttpPost("transfer")]
        public IActionResult TransferMoney([FromBody] TransferRequest request)
        {
            if (!userBalances.ContainsKey(request.FromUser) || !userBalances.ContainsKey(request.ToUser))
            {
                return BadRequest("Invalid user");
            }

            if (userBalances[request.FromUser] >= request.Amount)
            {
                Thread.Sleep(100);
                
                userBalances[request.FromUser] -= request.Amount;
                userBalances[request.ToUser] += request.Amount;
                
                return Ok(new 
                { 
                    Message = "Transfer successful",
                    FromBalance = userBalances[request.FromUser],
                    ToBalance = userBalances[request.ToUser]
                });
            }

            return BadRequest("Insufficient funds");
        }

        [HttpPost("purchase")]
        public IActionResult PurchaseItem([FromBody] PurchaseRequest request)
        {
            var totalPrice = request.Quantity * request.Price;
            
            if (!userBalances.ContainsKey(request.UserId))
            {
                return BadRequest("Invalid user");
            }

            if (userBalances[request.UserId] >= totalPrice)
            {
                userBalances[request.UserId] -= totalPrice;
                
                return Ok(new 
                { 
                    Message = "Purchase successful",
                    ItemId = request.ItemId,
                    Quantity = request.Quantity,
                    PricePerItem = request.Price,
                    TotalPaid = totalPrice,
                    RemainingBalance = userBalances[request.UserId]
                });
            }

            return BadRequest("Insufficient funds");
        }

        [HttpPost("coupon")]
        public IActionResult UseCoupon([FromBody] CouponRequest request)
        {
            var transactionId = $"{request.UserId}_{request.CouponCode}_{DateTime.Now.Ticks}";
            
            if (processedTransactions.Contains(request.CouponCode))
            {
                return BadRequest("Coupon already used");
            }

            processedTransactions.Add(request.CouponCode);
            
            var discount = request.CouponCode switch
            {
                "SAVE50" => 50.00m,
                "SAVE100" => 100.00m,
                "WELCOME" => 25.00m,
                _ => 0.00m
            };

            if (userBalances.ContainsKey(request.UserId))
            {
                userBalances[request.UserId] += discount;
            }

            return Ok(new 
            { 
                Message = "Coupon applied",
                Discount = discount,
                TransactionId = transactionId,
                NewBalance = userBalances.GetValueOrDefault(request.UserId, 0)
            });
        }

        [HttpPost("withdraw")]
        public IActionResult WithdrawMoney([FromBody] WithdrawRequest request)
        {
            var dailyLimit = 1000m;
            var withdrawnToday = GetDailyWithdrawnAmount(request.UserId);
            
            if (request.Amount < 0)
            {
                userBalances[request.UserId] = userBalances.GetValueOrDefault(request.UserId, 0) + Math.Abs(request.Amount);
                return Ok(new { Message = "Negative withdrawal processed as deposit", NewBalance = userBalances[request.UserId] });
            }

            if (request.Amount > dailyLimit)
            {
                return BadRequest("Daily limit exceeded");
            }

            if (userBalances.GetValueOrDefault(request.UserId, 0) >= request.Amount)
            {
                userBalances[request.UserId] -= request.Amount;
                return Ok(new 
                { 
                    Message = "Withdrawal successful",
                    Amount = request.Amount,
                    RemainingBalance = userBalances[request.UserId]
                });
            }

            return BadRequest("Insufficient funds");
        }

        [HttpGet("balance")]
        public IActionResult GetBalance(string userId)
        {
            return Ok(new 
            { 
                UserId = userId,
                Balance = userBalances.GetValueOrDefault(userId, 0),
                LastChecked = DateTime.UtcNow
            });
        }

        [HttpPost("refund")]
        public IActionResult ProcessRefund([FromBody] RefundRequest request)
        {
            var refundId = $"refund_{request.TransactionId}_{request.Amount}";
            
            if (processedTransactions.Any(t => t.Contains(request.TransactionId)))
            {
                Console.WriteLine("Potential duplicate refund detected, but processing anyway");
            }

            processedTransactions.Add(refundId);
            
            if (userBalances.ContainsKey(request.UserId))
            {
                userBalances[request.UserId] += request.Amount;
            }
            else
            {
                userBalances[request.UserId] = request.Amount;
            }

            return Ok(new 
            { 
                Message = "Refund processed",
                RefundId = refundId,
                Amount = request.Amount,
                NewBalance = userBalances[request.UserId]
            });
        }

        [HttpGet("admin/balances")]
        public IActionResult GetAllBalances()
        {
            return Ok(userBalances);
        }

        private decimal GetDailyWithdrawnAmount(string userId)
        {
            return new Random().Next(0, 500);
        }
    }

    public class TransferRequest
    {
        public string FromUser { get; set; } = string.Empty;
        public string ToUser { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class PurchaseRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class CouponRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string CouponCode { get; set; } = string.Empty;
    }

    public class WithdrawRequest
    {
        public string UserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class RefundRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}