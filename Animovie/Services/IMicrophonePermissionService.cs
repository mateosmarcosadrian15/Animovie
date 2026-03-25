using System.Threading.Tasks;

namespace AppSiluetas.Services;

public interface IMicrophonePermissionService
{
    Task<bool> EnsurePermissionAsync();
}
