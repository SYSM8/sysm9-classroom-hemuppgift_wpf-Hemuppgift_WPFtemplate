namespace Hemuppgift_WPFtemplate;

public partial class GridWindow : System.Windows.Window
{
    public GridWindow()
    {
        InitializeComponent();
    }

    public void Apply(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(RowInput.Text) || string.IsNullOrWhiteSpace(ColumnInput.Text) ||
            !int.TryParse(RowInput.Text, out _) || !int.TryParse(ColumnInput.Text, out_))
        {
            MessageBox.Show("Inmatningsfält antingen tomma eller ej tillåtna heltal inmatade, vänligen försök igen");
            return;
        }

        int row = int.Parse(RowInput.Text);
        int col = int.Parse(ColumnInput.Text);

        if (row < 0 || row > 3 || col < 0 || col > 3)
        {
            MessageBox.Show("Inte korrekta värden, enbart heltal 0-3 tillåtet i rad/kolumn.");
            return;
        }

        Button button1 = new Button
        {
            Background = Brushes.LightGreen,
            Content = $"{row}, {col}"
        };

        Grid.SetRow(button1, row);
        Grid.SetColumn(button1, col);
        MainGrid.Children.Add(button1);
    }
}