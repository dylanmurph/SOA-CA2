using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using SOA_CA2.Shared.DTOs.Tournaments;

namespace SOA_CA2.Client.Pages
{
    public partial class Tournaments
    {
        [Inject]
        private HttpClient Http { get; set; } = default!;

        private List<TournamentDTO>? tournaments;
        private string? errorMessage;

        private static readonly JsonSerializerOptions jsonOptions = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        protected override async Task OnInitializedAsync()
        {
            try
            {
                tournaments = await Http.GetFromJsonAsync<List<TournamentDTO>>("api/v1/tournaments", jsonOptions);
            }
            catch (Exception ex)
            {
                errorMessage = $"Unable to load tournaments: {ex.Message}";
            }
        }
    }
}