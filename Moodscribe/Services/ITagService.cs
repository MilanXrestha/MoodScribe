using Moodscribe.Common;
using Moodscribe.Models;

namespace Moodscribe.Services;

public interface ITagService
{
    Task<ServiceResult<List<TagDisplayModel>>> GetAllTagsAsync(int userId);
    Task<ServiceResult<List<TagDisplayModel>>> GetPredefinedTagsAsync();
    Task<ServiceResult<List<TagDisplayModel>>> GetUserCustomTagsAsync(int userId);
    Task<ServiceResult<TagDisplayModel>> CreateCustomTagAsync(int userId, string tagName);
}