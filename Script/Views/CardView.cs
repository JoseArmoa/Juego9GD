using Godot;
using Entidades;

public partial class CardView : Panel
{
	[Export] private TextureRect _image;

	// Ruta de la carta boca abajo
	private static readonly string BackPath = "res://Assets/Cover.png";

	public override void _Ready()
	{
		if (_image == null)
		{
			GD.PrintErr("CardView: _image no está asignado en el editor");
			return;
		}

		// Ajuste correcto de la imagen al panel
		_image.StretchMode = TextureRect.StretchModeEnum.KeepAspect; // o KeepAspectCovered según prefieras
		_image.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		_image.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
	}

	/// <summary>
	/// Asigna la carta a la vista. Si la carta es null, se muestra boca abajo.
	/// </summary>
	public void SetCard(Carta? carta)
	{
		if (_image == null) return;

		string path = carta == null ? BackPath : $"res://Assets/{carta.GetFileName()}";
		var texture = GD.Load<Texture2D>(path);

		if (texture == null)
		{
			GD.PrintErr($"No se pudo cargar la imagen de la carta: {path}");
			return;
		}

		_image.Texture = texture;
	}
}
