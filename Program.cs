using ConsoleFrames;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// All frames test
#if true
foreach (Type type in typeof(IFrame).Assembly.GetTypes())
{
	if (type == typeof(IFrame) || !typeof(IFrame).IsAssignableFrom(type))
		continue;

	IFrame frame = (IFrame)Activator.CreateInstance(type)!;

	//Console.WriteLine(frame.Empty());
	//Console.WriteLine(frame.Tiles());
	Console.WriteLine($"{frame.Name}:");
	Console.WriteLine(frame.EmptyAndTiles());
}
#endif

// Frame wrapping test
#if true
{
	IFrame frame1 = new Frame_Single_Thick();
	FramePadding paddingInner = new();
	paddingInner.Left = 2;
	paddingInner.Right = 2;
	paddingInner.Top = 1;
	paddingInner.Bottom = 1;

	IFrame frame2 = new Frame_Double();
	FramePadding paddingOuter = new();
	paddingOuter.Left = 2;
	paddingOuter.Right = 4;
	paddingOuter.Top = 1;
	paddingOuter.Bottom = 3;

	IFrame frame3 = new Frame_Single_Rounded();

	Console.WriteLine($"Frame wrapping text:");
	Console.WriteLine(frame3.Wrap("Hello world!\nHas new lines!\nAnd                          lot's of spaces!", paddingOuter));

	Console.WriteLine($"Frame wrapping other frame that wraps text:");
	Console.WriteLine(frame1.Wrap(frame2.Wrap("Hello world!\nHas new lines!\nAnd                          lot's of spaces!", paddingInner), paddingOuter));
}
#endif

// Table
#if true
{
	IFrame frame1 = new Frame_Single_Rounded();

	IFrame frame2 = new Frame_Dashed1_Thick();
	FramePadding padding1 = new();
	padding1.Left = 2;
	padding1.Right = 2;
	padding1.Top = 0;
	padding1.Bottom = 0;

	IFrame frame3 = new Frame_Double();
	FramePadding padding2 = new();
	padding2.Left = 2;
	padding2.Right = 2;
	padding2.Top = 1;
	padding2.Bottom = 1;

	FrameTable table1 = new("Table 1", frame3, padding1);
	table1.AddRow("#", "1", "2", "3", "4");
	table1.AddRow("A", "*", " ", " ", "*");
	table1.AddRow("B", "*", "*", " ", " ");
	table1.AddRow("C", " ", " ", "*", " ");

	Console.WriteLine("Simple table:");
	Console.WriteLine(table1.ToString());

	Console.WriteLine("Table wrapped in frame:");
	FrameTable table2 = new("Table 2", frame1, padding1);
	table2.AddRow("1", "2", "3");
	table2.AddRow("Hello", "world", "!");
	table2.AddRow("Even\nnew lines!", "And long lines\nare supported!", "(⌐■_■)");
	Console.WriteLine(frame2.Wrap(table2.ToString(), padding2));
}
#endif

Console.ReadLine();
