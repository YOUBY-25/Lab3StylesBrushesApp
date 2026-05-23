using System;
using System.Windows;

namespace Lab3StylesBrushesApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            OptionsBox.ItemsSource = Logic.GetOptions();
            OptionsBox.SelectedIndex = 0;
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double x = double.Parse(XBox.Text);
                double y = double.Parse(YBox.Text);
                double z = double.Parse(ZBox.Text);

                FunctionOption selected = (FunctionOption)OptionsBox.SelectedItem;
                double result = selected.Formula(x, y, z);

                ResultText.Text = "Result: " + result;
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers for X, Y, and Z.");
            }
        }
    }
}