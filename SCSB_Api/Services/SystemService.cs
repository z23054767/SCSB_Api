using TD1_Abstractions.Contracts;
using TD1_Abstractions.Interfaces;

namespace SCSB_Api.Services;

/// <summary>
/// 海營系統服務實作
/// </summary>
public class SystemService : ISystemService
{
    /// <summary>
    /// 世界提供者
    /// </summary>
    private readonly IWorldProvider _worldProvider;

    /// <summary>
    /// 建構子
    /// </summary>
    /// <param name="worldProvider">世界提供者</param>
    public SystemService(IWorldProvider worldProvider)
    {
        _worldProvider = worldProvider;
    }

    /// <summary>
    /// 取得系統狀態
    /// </summary>
    /// <returns></returns>
    public ApiResponse<string> GetStatus()
    {
        string world = _worldProvider.WorldID.ToString();

        return ApiResponse<string>.Ok($"TD1 API is running - {world}");
    }

}