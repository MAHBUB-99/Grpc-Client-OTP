using gRPC_Client.Models;
using gRPC_Client.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gRPC_Client.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtpController : ControllerBase
    {
        private readonly OtpGrpcClientService _grpcClient;
        public OtpController(OtpGrpcClientService otpGrpcClient)
        {
            _grpcClient = otpGrpcClient;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] string phoneNumber)
        {
            var result = await _grpcClient.GenerateOtp(phoneNumber);
            return Ok(result);
        }

        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifyRequest request)
        {
            var result = await _grpcClient.VerifyOtp(request.PhoneNumber, request.Otp);
            return Ok(result);
        }

    }
}
