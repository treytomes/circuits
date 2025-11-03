using RetroTK.States;

namespace RetroTK.Services;

public interface IGameEngine
{
	Task RunAsync(IGameState initialState, CancellationToken cancellationToken = default);
}