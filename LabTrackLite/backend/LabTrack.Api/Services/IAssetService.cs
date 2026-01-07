using LabTrack.Api.Models;

namespace LabTrack.Api.Services;

public interface IAssetService
{
    Task<PagedResult<Asset>> GetAssetsAsync(int page, int pageSize);
    Task<Asset?> GetAssetByIdAsync(int id);
    Task<ServiceResult<Asset>> CreateAssetAsync(Asset asset);
    Task<ServiceResult<Asset>> UpdateAssetAsync(int id, Asset asset);
    Task<ServiceResult<bool>> DeleteAssetAsync(int id);
}

public record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize);
public record ServiceResult<T>(bool Success, string? Message = null, T? Data = null);
