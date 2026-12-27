using OpsDesk.Web.Models;

namespace OpsDesk.Web.Services
{
    public class TicketApiService
    {
        private readonly HttpClient _httpClient;

        public TicketApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<TicketResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var tickets = await _httpClient.GetFromJsonAsync<List<TicketResponse>>(
                "api/tickets",
                cancellationToken
            );

            return tickets ?? [];
        }

        public async Task<TicketResponse> CreateAsync(
            CreateTicketRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/tickets",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var ticket = await response.Content.ReadFromJsonAsync<TicketResponse>(
                cancellationToken: cancellationToken);

            return ticket ?? throw new InvalidOperationException("A Api não retornou o ticket criado");

        }
    }
}
