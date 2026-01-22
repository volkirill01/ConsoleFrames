using System.Text;

namespace ConsoleFrames;

public class FrameTable
{
	public readonly string Name;
	public readonly IFrame Frame;
	public readonly FramePadding Padding;

	private List<List<string>> m_Rows = new();

	public FrameTable(string name, IFrame frame, FramePadding padding)
	{
		this.Name = name;
		this.Frame = frame;
		this.Padding = padding;
	}

	public void AddRow(params object[] args)
	{
		var row = args.Cast<string>().ToList();

		if (m_Rows.Count > 0 && row.Count != m_Rows[0].Count)
			throw new Exception("Row must contain same number of columns that table contains");

		m_Rows.Add(row);
	}

	public override string ToString()
	{
		StringBuilder sb = new();
		if (m_Rows.Count == 0)
			return sb.ToString();

		int columnCount = m_Rows[0].Count;
		int rowCount = m_Rows.Count;
		List<uint> columnWidths = Enumerable.Repeat(0u, columnCount).ToList();
		List<uint> rowHeights = Enumerable.Repeat(0u, rowCount).ToList();

		for (int r = 0; r < m_Rows.Count; r++)
		{
			List<string> row = m_Rows[r];
			rowHeights.Add(0);

			for (int c = 0; c < row.Count; c++)
			{
				string column = row[c];

				uint columnHeight = 0;
				foreach (string line in column.Split('\n'))
				{
					columnWidths[c] = Math.Max(columnWidths[c], (uint)line.Length);
					columnHeight++;
				}
				rowHeights[r] = Math.Max(rowHeights[r], columnHeight);
			}
		}

		// Top row
		sb.Append(Frame.TopLeft);
		for (int c = 0; c < columnCount; c++)
		{
			uint width = columnWidths[c] + Padding.Left + Padding.Right;

			sb.Append(new String(Frame.Horizontal, (int)width));
			if (c < columnCount - 1)
				sb.Append(Frame.Horizontal_Bottom);
		}
		sb.Append(Frame.TopRight);
		sb.Append('\n');

		for (int r = 0; r < rowCount; r++)
		{
			uint height = rowHeights[r];

			// Top padding
			if (Padding.Top > 0)
			{
				sb.Append(Frame.Vertical);

				for (int c = 0; c < columnCount; c++)
				{
					uint width = columnWidths[c] + Padding.Left + Padding.Right;

					for (int y = 0; y < Padding.Top; y++)
					{
						sb.Append(new String(Frame.Space, (int)width));
						sb.Append(Frame.Vertical);
					}
				}
				sb.Append('\n');
			}

			// Body
			for (int y = 0; y < height; y++)
			{
				sb.Append(Frame.Vertical);

				for (int c = 0; c < columnCount; c++)
				{
					string column = m_Rows[r][c];
					uint width = columnWidths[c];

					sb.Append(new String(Frame.Space, (int)Padding.Left));

					var lines = column.Split('\n');
					if (y < lines.Length)
					{
						sb.Append(column.Split('\n')[y]);
						sb.Append(new String(Frame.Space, (int)width - column.Split('\n')[y].Length));
					}
					else
						sb.Append(new String(Frame.Space, (int)width));

					sb.Append(new String(Frame.Space, (int)Padding.Right));
					sb.Append(Frame.Vertical);
				}
				sb.Append('\n');
			}

			// Bottom padding
			if (Padding.Bottom > 0)
			{
				sb.Append(Frame.Vertical);

				for (int c = 0; c < columnCount; c++)
				{
					uint width = columnWidths[c] + Padding.Left + Padding.Right;

					for (int y = 0; y < Padding.Bottom; y++)
					{
						sb.Append(new String(Frame.Space, (int)width));
						sb.Append(Frame.Vertical);
					}
				}
				sb.Append('\n');
			}

			// Separating row
			if (r < rowCount - 1)
			{
				sb.Append(Frame.Vertical_Right);

				for (int c = 0; c < columnCount; c++)
				{
					uint width = columnWidths[c] + Padding.Left + Padding.Right;

					sb.Append(new String(Frame.Horizontal, (int)width));
					if (c < columnCount - 1)
						sb.Append(Frame.HorizontalVertical);
				}
				sb.Append(Frame.Vertical_Left);
				sb.Append('\n');
			}
		}

		// Bottom row
		sb.Append(Frame.BottomLeft);
		for (int c = 0; c < columnCount; c++)
		{
			uint width = columnWidths[c] + Padding.Left + Padding.Right;

			sb.Append(new String(Frame.Horizontal, (int)width));
			if (c < columnCount - 1)
				sb.Append(Frame.Horizontal_Top);
		}
		sb.Append(Frame.BottomRight);

		return sb.ToString();
	}
}
