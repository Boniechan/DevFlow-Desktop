using Supabase;

namespace DevFlow.Infrastructure
{
    
    public interface ISupabaseService
    {
        Client Client { get; }
        Task InitializeAsync();
    }
    public class SupabaseService : ISupabaseService
    {
        private readonly Client _client;

        public SupabaseService(string url, string anonKey)
        {
            var options = new SupabaseOptions
            {
                AutoConnectRealtime = true,
                Schema = "public"
            };

            _client = new Client(url, anonKey, options);
        }

        public Client Client => _client;

        public async Task InitializeAsync()
        {
            await _client.InitializeAsync();
        }
    }
}