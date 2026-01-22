using System.Text;

namespace ConsoleFrames;

public struct FramePadding
{
	public uint Left;
	public uint Right;
	public uint Top;
	public uint Bottom;
}

public interface IFrame
{
	public string Name { get; }

	public char Horizontal { get; }
	public char Vertical { get; }

	public char TopLeft { get; }
	public char TopRight { get; }
	public char BottomLeft { get; }
	public char BottomRight { get; }

	public char Horizontal_Top { get; }
	public char Horizontal_Bottom { get; }
	public char Vertical_Left { get; }
	public char Vertical_Right { get; }

	public char HorizontalVertical { get; }
	public char Space { get; }

	public string Tiles()
	{
		return $"""
				{TopLeft}{Horizontal}{Horizontal}{Horizontal}{Horizontal_Bottom}{Horizontal}{Horizontal}{Horizontal}{TopRight}
				{Vertical}{Space}{Space}{Space}{Vertical_Right}{Horizontal}{Horizontal}{Horizontal}{Vertical_Left}
				{Vertical_Right}{Horizontal}{Horizontal_Bottom}{Horizontal}{HorizontalVertical}{Horizontal}{Horizontal}{Horizontal}{Vertical_Left}
				{Vertical}{Space}{Vertical}{Space}{Vertical}{Space}{Space}{Space}{Vertical}
				{BottomLeft}{Horizontal}{Horizontal_Top}{Horizontal}{Horizontal_Top}{Horizontal}{Horizontal}{Horizontal}{BottomRight}
				""";
	}

	public string Empty()
	{
		return $"""
				{TopLeft}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{TopRight}
				{Vertical}{Space}{Space}{Space}{Space}{Space}{Space}{Space}{Vertical}
				{Vertical}{Space}{Space}{Space}{Space}{Space}{Space}{Space}{Vertical}
				{Vertical}{Space}{Space}{Space}{Space}{Space}{Space}{Space}{Vertical}
				{BottomLeft}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{BottomRight}
				""";
	}

	public string EmptyAndTiles()
	{
		return $"""
				{TopLeft}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{TopRight}  {TopLeft}{Horizontal}{Horizontal}{Horizontal}{Horizontal_Bottom}{Horizontal}{Horizontal}{Horizontal}{TopRight}
				{Vertical}{Space}{Space}{Space}{Space}{Space}{Space}{Space}{Vertical}  {Vertical}{Space}{Space}{Space}{Vertical_Right}{Horizontal}{Horizontal}{Horizontal}{Vertical_Left}
				{Vertical}{Space}{Space}{Space}{Space}{Space}{Space}{Space}{Vertical}  {Vertical_Right}{Horizontal}{Horizontal_Bottom}{Horizontal}{HorizontalVertical}{Horizontal}{Horizontal}{Horizontal}{Vertical_Left}
				{Vertical}{Space}{Space}{Space}{Space}{Space}{Space}{Space}{Vertical}  {Vertical}{Space}{Vertical}{Space}{Vertical}{Space}{Space}{Space}{Vertical}
				{BottomLeft}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{Horizontal}{BottomRight}  {BottomLeft}{Horizontal}{Horizontal_Top}{Horizontal}{Horizontal_Top}{Horizontal}{Horizontal}{Horizontal}{BottomRight}
				""";
	}

	public string Wrap(string text, FramePadding padding = new())
	{
		uint height = 0;
		uint width = 0;
		foreach (string line in text.Split('\n'))
		{
			height++;
			width = Math.Max(width, (uint)line.Length);
		}

		StringBuilder sb = new();

		// Top row
		sb.Append(TopLeft);
		sb.Append(new String(Horizontal, (int)(width + padding.Left + padding.Right)));
		sb.Append(TopRight);
		sb.Append('\n');

		// Top padding
		for (int i = 0; i < padding.Top; i++)
		{
			sb.Append(Vertical);
			sb.Append(new String(Space, (int)(width + padding.Left + padding.Right)));
			sb.Append(Vertical);
			sb.Append('\n');
		}

		// Body
		foreach (string line in text.Split('\n'))
		{
			sb.Append(Vertical);
			if (padding.Left > 0)
				sb.Append(new String(Space, (int)padding.Left));

			sb.Append(line); sb.Append(new String(Space, (int)width - line.Length));

			if (padding.Right > 0)
				sb.Append(new String(Space, (int)padding.Right));
			sb.Append(Vertical);

			sb.Append('\n');
		}

		// Bottom padding
		for (int i = 0; i < padding.Bottom; i++)
		{
			sb.Append(Vertical);
			sb.Append(new String(Space, (int)(width + padding.Left + padding.Right)));
			sb.Append(Vertical);
			sb.Append('\n');
		}

		// Bottom row
		sb.Append(BottomLeft);
		sb.Append(new String(Horizontal, (int)(width + padding.Left + padding.Right)));
		sb.Append(BottomRight);

		return sb.ToString();
	}
}