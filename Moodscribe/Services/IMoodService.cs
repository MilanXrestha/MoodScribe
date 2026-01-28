using Moodscribe.Common;
using Moodscribe.Models;

namespace Moodscribe.Services;

public interface IMoodService
{
    Task<ServiceResult<List<MoodDisplayModel>>> GetAllMoodsAsync();
    Task<ServiceResult<List<MoodDisplayModel>>> GetMoodsByCategoryAsync(string category);
}