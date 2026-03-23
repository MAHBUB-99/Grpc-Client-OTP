using Grpc.Net.Client;
using OtpGrpcService;

namespace gRPC_Client.Services
{
    public class OtpGrpcClientService
    {
        private readonly OtpService.OtpServiceClient _client;
        public OtpGrpcClientService()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7284");
            _client = new OtpService.OtpServiceClient(channel);
        }
        public async Task<Response> GenerateOtp(string phoneNumber)
        {
            var request = new GenerateOtpRequest
            {
                PhoneNumber = phoneNumber
            };

            return await _client.GenerateOtpAsync(request);
        }

        public async Task<Response> VerifyOtp(string phoneNumber, string otp)
        {
            var request = new VerifyOtpRequest
            {
                PhoneNumber = phoneNumber,
                Otp = otp
            };

            return await _client.VerifyOtpAsync(request);
        }
    }
}
