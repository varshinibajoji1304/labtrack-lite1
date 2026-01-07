using Microsoft.EntityFrameworkCore;
using LabTrack.Api.Data;
using LabTrack.Api.Models;

namespace LabTrack.Api.Services;

public class AssetService : IAssetService
{
    private readonly AppDbContext _context;

    public AssetService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Asset>> GetAssetsAsync(int page, int pageSize)
    {
        var query = _context.Assets.AsQueryable();
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(a => a.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Asset>(items, totalCount, page, pageSize);
    }

    public async Task<Asset?> GetAssetByIdAsync(int id)
    {
        return await _context.Assets.FindAsync(id);
    }

    public async Task<ServiceResult<Asset>> CreateAssetAsync(Asset asset)
    {
        if (await _context.Assets.AnyAsync(a => a.QrCode == asset.QrCode))
        {
            return new ServiceResult<Asset>(false, "QR code already exists");
        }

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();
        return new ServiceResult<Asset>(true, "Asset created successfully", asset);
    }

    public async Task<ServiceResult<Asset>> UpdateAssetAsync(int id, Asset asset)
    {
        var existingAsset = await _context.Assets.FindAsync(id);
        if (existingAsset == null)
        {
            return new ServiceResult<Asset>(false, "Asset not found");
        }

        if (await _context.Assets.AnyAsync(a => a.QrCode == asset.QrCode && a.Id != id))
        {
            return new ServiceResult<Asset>(false, "QR code already exists");
        }

        existingAsset.Name = asset.Name;
        existingAsset.Category = asset.Category;
        existingAsset.Location = asset.Location;
        existingAsset.QrCode = asset.QrCode;

        await _context.SaveChangesAsync();
        return new ServiceResult<Asset>(true, "Asset updated successfully", existingAsset);
    }

    public async Task<ServiceResult<bool>> DeleteAssetAsync(int id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null)
        {
            return new ServiceResult<bool>(false, "Asset not found");
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        return new ServiceResult<bool>(true, "Asset deleted successfully", true);
    }
}
