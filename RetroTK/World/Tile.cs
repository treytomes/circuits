using RetroTK.Gfx;
using OpenTK.Mathematics;

namespace RetroTK.World;

public class Tile
{
	#region Fields

	public readonly int Id;
	private readonly IImageRef _image;

	#endregion

	#region Constructors

	public Tile(int id, IImageRef image)
	{
		Id = id;
		_image = image;
	}

	#endregion

	#region Methods

	public void Render(IRenderingContext rc, Vector2 position)
	{
		_image.Render(rc, position);
	}

	#endregion
}