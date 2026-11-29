using Godot;

namespace DiskTools
{
	public static class DiskToolMethods{
		public static Texture2D TextureFromDisk(string filePath)
		{
			Image image = Image.LoadFromFile(filePath);
			
			// Check if loading succeeded
			if (image == null)
			{
			    GD.PrintErr($"Failed to load image at: {filePath}");
			    return null;
			}

			// 2. Convert the Image into an ImageTexture (which inherits from Texture2D)
			ImageTexture texture = ImageTexture.CreateFromImage(image);
			return texture;
		}
	}
}
