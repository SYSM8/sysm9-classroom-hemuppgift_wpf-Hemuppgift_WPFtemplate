namespace Hemuppgift_WPFtemplate;

public partial class WrapPanelWindow : System.Windows.Window
{
    public WrapPanelWindow()
    {
        InitializeComponent();
    }

    public void SwapOrientation(object sender, RoutedEventArgs e)
    {
        if (Horizontal.IsChecked == true)
        {
            Ellipses.Orientation = Orientation.Horizontal;
        }

        else if (Vertical.IsChecked == true)
        {
            Ellipses.Orientation = Orientation.Vertical;
        }
    }
}