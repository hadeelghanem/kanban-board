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
    /// Interaction logic for TasksView.xaml
    /// </summary>
    public partial class TasksView : Window 
    {
      
      
        private UserModel userModel;
        public UserModel UserModel { get { return userModel; } set { userModel = value; } }
        private TasksViewModel viewModel;
        public TasksViewModel ViewModel { get { return viewModel; } set { viewModel = value; } }
     

        public TasksView(UserModel userModel, TasksViewModel taskViewModel)
        {
            InitializeComponent();
            this.userModel = userModel;
            this.viewModel = taskViewModel;
            this.DataContext = viewModel;
          
        }


        /// <summary>
        ///  //event handler for returning to the boardView
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            BoardView board = new BoardView(UserModel);
            board.Show();
            this.Close();
        }
    }
}
