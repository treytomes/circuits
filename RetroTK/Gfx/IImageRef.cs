using OpenTK.Mathematics;

namespace RetroTK.Gfx;

interface IImageRef
{
	void Render(IRenderingContext rc, Vector2 position);
}