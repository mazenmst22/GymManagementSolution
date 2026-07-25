using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMemberservice
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct);
        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct);
        Task<MemberToUpdateViewModel> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct);
        Task<bool> GetMemberToUpdateAsync(int memberId,  CancellationToken ct);
        Task<bool> UpdateMemberAsync(int memberId,MemberToUpdateViewModel model, CancellationToken ct);
        Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct);

    }
}
