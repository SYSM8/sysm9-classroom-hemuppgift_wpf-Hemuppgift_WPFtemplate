namespace Hemuppgift_WPFtemplate;

public partial class StackPanelWindow : System.Windows.Window
{
    public StackPanelWindow()
    {
        InitializeComponent();
    }

    public void SwapOrientation(object sender, RoutedEventArgs e)
    {
        if (Horizontal.IsChecked)
        {
            Rectangles.Orientation = Orientation.Horizontal;
        }

        else if (Vertical.IsChecked)
        {
            Rectangles.Orientation = Orientation.Vertical;
        }
    }
}