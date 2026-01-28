using Moodscribe.Common;
using Moodscribe.Models;

namespace Moodscribe.Services;

public interface IJournalService
{
    Task<ServiceResult<JournalEntryDisplayModel>> CreateEntryAsync(int userId, JournalEntryViewModel model);
    Task<ServiceResult<JournalEntryDisplayModel>> UpdateEntryAsync(int userId, int entryId, JournalEntryViewModel model);
    Task<ServiceResult<bool>> DeleteEntryAsync(int userId, int entryId);
    Task<ServiceResult<JournalEntryDisplayModel>> GetEntryByIdAsync(int userId, int entryId);
    Task<ServiceResult<JournalEntryDisplayModel>> GetEntryByDateAsync(int userId, DateTime date);
    Task<ServiceResult<List<JournalEntryDisplayModel>>> GetEntriesAsync(int userId, int page = 1, int pageSize = 10);
    Task<ServiceResult<List<JournalEntryDisplayModel>>> SearchEntriesAsync(int userId, JournalSearchFilter filter);
    Task<ServiceResult<bool>> HasEntryForDateAsync(int userId, DateTime date);
}