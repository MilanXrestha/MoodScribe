// Services/IStreakService.cs
using Moodscribe.Common;
using Moodscribe.Models;

namespace Moodscribe.Services;

public interface IStreakService
{
    Task<ServiceResult<StreakInfo>> GetStreakInfoAsync(int userId);
    Task UpdateStreakAsync(int userId, DateTime entryDate);
    Task RecalculateStreakAsync(int userId);
}