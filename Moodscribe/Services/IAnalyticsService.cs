// Services/IAnalyticsService.cs
using Moodscribe.Common;
using Moodscribe.Models;

namespace Moodscribe.Services;

public interface IAnalyticsService
{
    Task<ServiceResult<AnalyticsData>> GetAnalyticsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);
}