using System.Threading.Tasks;

namespace AppSiluetas.Services;

public interface IAudioRecorder
{
    Task<byte[]> RecordAsync(int seconds);
}
