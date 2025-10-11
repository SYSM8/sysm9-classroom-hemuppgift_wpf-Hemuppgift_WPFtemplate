namespace Hemuppgift_WPFtemplate;

public partial class DockPanelWindow : System.Windows.Controls.Page
{
    public DockPanelWindow()
    {
        InitializeComponent();
    }

    public void ShowImage(object sender, RoutedEventArgs e)
    {
        Image image = new Image();
        Uri uri = new Uri("TrophyImage.jpg");

        BitmapImage bitImg = new BitmapImage(uri);

        image.Source = bitImg;
        Mid.Content = image;
    }
}