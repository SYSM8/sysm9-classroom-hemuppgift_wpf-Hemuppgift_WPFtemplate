using System.Windows;

namespace Hemuppgift_WPFtemplate
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void Open_GridWindow(object sender, RoutedEventArgs e)
        {
            GridWindow newWindow = new GridWindow();
            GridWindow.Show();
        }

        public void Open_StackPanelWindow(object sender, RoutedEventArgs e)
        {
            StackPanelWindow newWindow = new StackPanelWindow();
            StackPanelWindow.Show();
        }

        public void Open_WrapPanelWindow(object sender, RoutedEventsArgs e)
        {
            WrapPanelWindow newWindow = new WrapPanelWindow();
            WrapPanelWindow.Show();
        }
    }
}