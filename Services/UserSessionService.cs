using EventEase.Models;
using Microsoft.JSInterop;

namespace EventEase.Services
{
    public class UserSessionService
    {
        private readonly IJSRuntime _jsRuntime;
        private const string UserKey = "currentUser";

        public UserSessionService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<User?> GetCurrentUserAsync()
        {
            var json = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UserKey);
            if (string.IsNullOrEmpty(json))
                return null;

            return System.Text.Json.JsonSerializer.Deserialize<User>(json);
        }

        public async Task SetCurrentUserAsync(User user)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(user);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserKey, json);
        }

        public async Task ClearSessionAsync()
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserKey);
        }

        public async Task RegisterForEventAsync(int eventId)
        {
            var user = await GetCurrentUserAsync();
            if (user != null && !user.RegisteredEventIds.Contains(eventId))
            {
                user.RegisteredEventIds.Add(eventId);
                await SetCurrentUserAsync(user);
            }
        }

        public async Task<bool> IsRegisteredForEventAsync(int eventId)
        {
            var user = await GetCurrentUserAsync();
            return user?.RegisteredEventIds.Contains(eventId) ?? false;
        }
    }
}