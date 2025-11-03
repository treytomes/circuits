using RetroTK.Services;

namespace RetroTK.World;

public interface ITileRepo
{
	void Load(IResourceManager resources);
	Tile Get(int id);
	Tile Get(TileRef tileRef);
}