namespace LabTrack.Api.Services;

public interface IChatbotService
{
    Task<string> ProcessQueryAsync(string query);
}
