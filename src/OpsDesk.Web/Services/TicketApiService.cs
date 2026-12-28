using OpsDesk.Web.Models.Tickets;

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

        public async Task<TicketResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetAsync(
            $"api/tickets/{id}",
            cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<TicketResponse>(
                    cancellationToken: cancellationToken);
        }

        public async Task<TicketResponse?> UpdateAsync(
            Guid id,
            UpdateTicketRequest request,
            CancellationToken cancellationToken = default
            )
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/tickets/{id}",
                request,
                cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TicketResponse>(
                cancellationToken: cancellationToken);
        }
    }
}
