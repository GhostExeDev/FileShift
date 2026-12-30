using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FileShift
{
    /// <summary>
    /// Interaction logic for SearchWindow.xaml
    /// </summary>
    public partial class SearchWindow : Window
    {
        private MainWindow main;

        public SearchWindow(MainWindow main)
        {
            InitializeComponent();
            this.main = main;
        }

        public void searchButton_Click(object sender, RoutedEventArgs e)
        {
            bool found = false;

            try
            {
                foreach (FileInfo item in main.fileListView.Items)
                {
                    if (item.Name.ToLower().Contains(searchTextBox.Text.ToLower()))
                    {
                        main.fileListView.SelectedItem = item;
                        main.fileListView.ScrollIntoView(item);

                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    System.Windows.MessageBox.Show("Nothing found", "Notice");
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);
            }
        }
    }
}