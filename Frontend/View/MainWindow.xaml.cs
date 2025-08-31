using Frontend.Model;
using Frontend.ViewModel;
using System;
using System.Collections.Generic;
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

namespace Frontend.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        protected MainViewModel viewModel;

        public MainWindow()
        {
            InitializeComponent();
              this.DataContext = new MainViewModel();
        this.viewModel = (MainViewModel)DataContext;

        }


        /// <summary>
        /// //event handler for login button click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            UserModel u = viewModel.Login();

            if (u != null)
            {
                BoardView boardView = new BoardView(u);
                boardView.Show();
                this.Close();
            }
        }


        /// <summary>
        ///  event handler for register button click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Register_Click(object sender, RoutedEventArgs e)
        {
           UserModel u = viewModel.Register();
            if (u != null) {
                BoardView board = new BoardView(u);
                board.Show();
                this.Close();
            }
        }
    }
}
