using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SegundaApi.Models;

namespace SegundaApi.Components.Pages
{
    public partial class Home
    {
        [Inject]
        private IHttpClientFactory HttpClientFactory { get; set; } = default!;

        private HttpClient httpClient;
        private static List<Users> Users = new List<Users>();

        protected override async Task OnInitializedAsync()
        {
            httpClient = HttpClientFactory.CreateClient("UserApi");
            await GetUsers();
        }

        private async Task GetUsers()
        {
            try
            {
                var result = await httpClient.GetAsync("User/GetUser");

                if (result.IsSuccessStatusCode) 
                {
                   Users = await result.Content.ReadFromJsonAsync <List<Users>> ();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ocurrio un error");
            }
        }
    }
}
