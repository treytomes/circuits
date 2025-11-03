using RetroTK.Events;
using RetroTK.States;

namespace RetroTK.Services;

interface IGameStateManager : IGameComponent, IEventHandler, IDisposable
{
	bool HasState { get; }
	GameState? CurrentState { get; }
	void EnterState(GameState state);
	bool LeaveState();
}
