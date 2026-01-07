using Microsoft.EntityFrameworkCore;
using LabTrack.Api.Data;

namespace LabTrack.Api.Services;

public class ChatbotService : IChatbotService
{
    private readonly AppDbContext _context;

    public ChatbotService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> ProcessQueryAsync(string query)
    {
        var lowerQuery = query.ToLower();

        if (lowerQuery.Contains("show all assets") || lowerQuery.Contains("list all assets"))
        {
            var assets = await _context.Assets.ToListAsync();
            if (!assets.Any())
                return "No assets found.";

            var response = "Here are all assets:\n";
            foreach (var asset in assets)
            {
                response += $"- {asset.Name} (Category: {asset.Category}, Location: {asset.Location})\n";
            }
            return response.Trim();
        }

        if (lowerQuery.Contains("assets in") && lowerQuery.Contains("lab"))
        {
            var location = ExtractLocation(lowerQuery);
            var assets = await _context.Assets.Where(a => a.Location.ToLower().Contains(location)).ToListAsync();
            if (!assets.Any())
                return $"No assets found in {location}.";

            var response = $"Assets in {location}:\n";
            foreach (var asset in assets)
            {
                response += $"- {asset.Name} (Category: {asset.Category})\n";
            }
            return response.Trim();
        }

        if (lowerQuery.Contains("list open tickets") || lowerQuery.Contains("show open tickets"))
        {
            var tickets = await _context.Tickets.Where(t => t.Status == "Open").ToListAsync();
            if (!tickets.Any())
                return "No open tickets found.";

            var response = "Open tickets:\n";
            foreach (var ticket in tickets)
            {
                response += $"- {ticket.Title} (Created: {ticket.CreatedAt.ToShortDateString()})\n";
            }
            return response.Trim();
        }

        if (lowerQuery.Contains("which assets are under maintenance") || lowerQuery.Contains("assets under maintenance"))
        {
            // Assuming tickets with status "In Progress" indicate maintenance
            var ticketIds = await _context.Tickets.Where(t => t.Status == "In Progress").Select(t => t.Id).ToListAsync();
            var assets = await _context.Assets.Where(a => ticketIds.Contains(a.Id)).ToListAsync();
            if (!assets.Any())
                return "No assets are currently under maintenance.";

            var response = "Assets under maintenance:\n";
            foreach (var asset in assets)
            {
                response += $"- {asset.Name} (Location: {asset.Location})\n";
            }
            return response.Trim();
        }

        return "I'm sorry, I didn't understand your query. Try asking about assets or tickets.";
    }

    private string ExtractLocation(string query)
    {
        // Simple extraction for demo purposes
        var words = query.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].ToLower() == "in" && i + 1 < words.Length)
            {
                return words[i + 1].ToLower();
            }
        }
        return "unknown";
    }
}
