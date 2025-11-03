namespace RetroTK.States;

interface IGameComponent
{
	void Load();
	void Unload();
	void Render(GameTime gameTime);
	void Update(GameTime gameTime);
}
