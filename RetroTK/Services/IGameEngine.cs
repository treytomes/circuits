namespace RetroTK.Services;

public interface IGameEngine
{
	Task RunAsync(CancellationToken cancellationToken = default);
}