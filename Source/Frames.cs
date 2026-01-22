namespace ConsoleFrames;

public class Frame_Single_Thin : IFrame
{
	public string Name => "Single Thin";

	public char Horizontal			=> '─';
	public char Vertical			=> '│';

	public char TopLeft				=> '┌';
	public char TopRight			=> '┐';
	public char BottomLeft			=> '└';
	public char BottomRight			=> '┘';

	public char Vertical_Right		=> '├';
	public char Vertical_Left		=> '┤';
	public char Horizontal_Bottom	=> '┬';
	public char Horizontal_Top		=> '┴';

	public char HorizontalVertical	=> '┼';
	public char Space				=> ' ';
}
public class Frame_Single_Thick : IFrame
{
	public string Name => "Single Thick";

	public char Horizontal			=> '━';
	public char Vertical			=> '┃';

	public char TopLeft				=> '┏';
	public char TopRight			=> '┓';
	public char BottomLeft			=> '┗';
	public char BottomRight			=> '┛';

	public char Horizontal_Top		=> '┻';
	public char Horizontal_Bottom	=> '┳';
	public char Vertical_Left		=> '┫';
	public char Vertical_Right		=> '┣';

	public char HorizontalVertical	=> '╋';
	public char Space				=> ' ';
}
public class Frame_Single_ThickHorizontal : IFrame
{
	public string Name => "Single Thick Horizontal";

	public char Horizontal			=> '─';
	public char Vertical			=> '┃';

	public char TopLeft				=> '┎';
	public char TopRight			=> '┒';
	public char BottomLeft			=> '┖';
	public char BottomRight			=> '┚';

	public char Horizontal_Top		=> '┸';
	public char Horizontal_Bottom	=> '┰';
	public char Vertical_Left		=> '┨';
	public char Vertical_Right		=> '┠';

	public char HorizontalVertical	=> '╂';
	public char Space				=> ' ';
}
public class Frame_Single_ThickVertical : IFrame
{
	public string Name => "Single Thick Vertical";

	public char Horizontal			=> '━';
	public char Vertical			=> '│';

	public char TopLeft				=> '┍';
	public char TopRight			=> '┑';
	public char BottomLeft			=> '┕';
	public char BottomRight			=> '┙';

	public char Horizontal_Top		=> '┷';
	public char Horizontal_Bottom	=> '┯';
	public char Vertical_Left		=> '┥';
	public char Vertical_Right		=> '┝';

	public char HorizontalVertical	=> '┿';
	public char Space				=> ' ';
}
public class Frame_Single_Rounded : IFrame
{
	public string Name => "Single Rounded";

	public char Horizontal			=> '─';
	public char Vertical			=> '│';

	public char TopLeft				=> '╭';
	public char TopRight			=> '╮';
	public char BottomLeft			=> '╰';
	public char BottomRight			=> '╯';

	public char Horizontal_Top		=> '┴';
	public char Horizontal_Bottom	=> '┬';
	public char Vertical_Left		=> '┤';
	public char Vertical_Right		=> '├';

	public char HorizontalVertical	=> '┼';
	public char Space				=> ' ';
}

public class Frame_Double : IFrame
{
	public string Name => "Double";

	public char Horizontal			=> '═';
	public char Vertical			=> '║';

	public char TopLeft				=> '╔';
	public char TopRight			=> '╗';
	public char BottomLeft			=> '╚';
	public char BottomRight			=> '╝';

	public char Horizontal_Top		=> '╩';
	public char Horizontal_Bottom	=> '╦';
	public char Vertical_Left		=> '╣';
	public char Vertical_Right		=> '╠';

	public char HorizontalVertical	=> '╬';
	public char Space				=> ' ';
}
public class Frame_DoubleVertical : IFrame
{
	public string Name => "Double Vertical";

	public char Horizontal			=> '═';
	public char Vertical			=> '│';

	public char TopLeft				=> '╒';
	public char TopRight			=> '╕';
	public char BottomLeft			=> '╘';
	public char BottomRight			=> '╛';

	public char Horizontal_Top		=> '╧';
	public char Horizontal_Bottom	=> '╤';
	public char Vertical_Left		=> '╡';
	public char Vertical_Right		=> '╞';

	public char HorizontalVertical	=> '╪';
	public char Space				=> ' ';
}
public class Frame_DoubleHorizontal : IFrame
{
	public string Name => "Double Horizontal";

	public char Horizontal			=> '─';
	public char Vertical			=> '║';

	public char TopLeft				=> '╓';
	public char TopRight			=> '╖';
	public char BottomLeft			=> '╙';
	public char BottomRight			=> '╜';

	public char Horizontal_Top		=> '╨';
	public char Horizontal_Bottom	=> '╥';
	public char Vertical_Left		=> '╢';
	public char Vertical_Right		=> '╟';

	public char HorizontalVertical	=> '╫';
	public char Space				=> ' ';
}

public class Frame_Dashed1_Thin : IFrame
{
	public string Name => "Dashed 1 Thin";

	public char Horizontal			=> '╌';
	public char Vertical			=> '╎';

	public char TopLeft				=> '┌';
	public char TopRight			=> '┐';
	public char BottomLeft			=> '└';
	public char BottomRight			=> '┘';

	public char Horizontal_Top		=> '┴';
	public char Horizontal_Bottom	=> '┬';
	public char Vertical_Left		=> '┤';
	public char Vertical_Right		=> '├';

	public char HorizontalVertical	=> '┼';
	public char Space				=> ' ';
}
public class Frame_Dashed1_Thick : IFrame
{
	public string Name => "Dashed 1 Thick";

	public char Horizontal			=> '╍';
	public char Vertical			=> '╏';
	
	public char TopLeft				=> '┏';
	public char TopRight			=> '┓';
	public char BottomLeft			=> '┗';
	public char BottomRight			=> '┛';

	public char Horizontal_Top		=> '┻';
	public char Horizontal_Bottom	=> '┳';
	public char Vertical_Left		=> '┫';
	public char Vertical_Right		=> '┣';

	public char HorizontalVertical	=> '╋';
	public char Space				=> ' ';
}
public class Frame_Dashed2_Thin : IFrame
{
	public string Name => "Dashed 2 Thin";

	public char Horizontal			=> '┄';
	public char Vertical			=> '┆';

	public char TopLeft				=> '┌';
	public char TopRight			=> '┐';
	public char BottomLeft			=> '└';
	public char BottomRight			=> '┘';

	public char Horizontal_Top		=> '┴';
	public char Horizontal_Bottom	=> '┬';
	public char Vertical_Left		=> '┤';
	public char Vertical_Right		=> '├';

	public char HorizontalVertical	=> '┼';
	public char Space				=> ' ';
}
public class Frame_Dashed2_Thick : IFrame
{
	public string Name => "Dashed 2 Thick";

	public char Horizontal			=> '┅';
	public char Vertical			=> '┇';
	
	public char TopLeft				=> '┏';
	public char TopRight			=> '┓';
	public char BottomLeft			=> '┗';
	public char BottomRight			=> '┛';

	public char Horizontal_Top		=> '┻';
	public char Horizontal_Bottom	=> '┳';
	public char Vertical_Left		=> '┫';
	public char Vertical_Right		=> '┣';

	public char HorizontalVertical	=> '╋';
	public char Space				=> ' ';
}
public class Frame_Dashed3_Thin : IFrame
{
	public string Name => "Dashed 3 Thin";

	public char Horizontal			=> '┈';
	public char Vertical			=> '┊';

	public char TopLeft				=> '┌';
	public char TopRight			=> '┐';
	public char BottomLeft			=> '└';
	public char BottomRight			=> '┘';

	public char Horizontal_Top		=> '┴';
	public char Horizontal_Bottom	=> '┬';
	public char Vertical_Left		=> '┤';
	public char Vertical_Right		=> '├';

	public char HorizontalVertical	=> '┼';
	public char Space				=> ' ';
}
public class Frame_Dashed3_Thick : IFrame
{
	public string Name => "Dashed 3 Thick";

	public char Horizontal			=> '┉';
	public char Vertical			=> '┋';
	
	public char TopLeft				=> '┏';
	public char TopRight			=> '┓';
	public char BottomLeft			=> '┗';
	public char BottomRight			=> '┛';

	public char Horizontal_Top		=> '┻';
	public char Horizontal_Bottom	=> '┳';
	public char Vertical_Left		=> '┫';
	public char Vertical_Right		=> '┣';

	public char HorizontalVertical	=> '╋';
	public char Space				=> ' ';
}