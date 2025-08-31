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
    /// Interaction logic for BoardView.xaml
    /// </summary>
    public partial class BoardView : Window
    {
        private BoardViewModel boardView;
        public BoardView(UserModel u)
        {
            InitializeComponent();
            this.boardView = new BoardViewModel(u);
            this.DataContext = boardView;
        }

        /// <summary>
        /// //event handler for creating a new board
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CreateBoard_Click(object sender, RoutedEventArgs e)
        {
            boardView.CreateBoard();
        }


        /// <summary>
        ///  //event handler for logging out
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            boardView.Logout();
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();

        }


        /// <summary>
        /// //event handler for deleting a board
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteBoard_Click(object sender, RoutedEventArgs e)
        {
            if (boardView.SelectedBoard != null)
            {
                boardView.DeleteBoard(boardView.SelectedBoard);
            }
            else
            {
                MessageBox.Show("Please select a board to delete.", "No Board Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }


        /*private void ListViewItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var item = sender as ListViewItem;
            if (item != null && item.IsSelected)
            {
                var board = item.DataContext as BoardModel;
                if (board != null)
                {
                    TasksView tasksView = new TasksView(boardView.user, new TasksViewModel(board.Id, boardView.user));
                    tasksView.Show();
                    this.Close();
                }
            }
        }
        */


        /// <summary>
        /// //event handler for viewing tasks of a selected board
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (boardView.SelectedBoard != null)
            {
                TasksView tasksView = new TasksView(boardView.user, new TasksViewModel(boardView.ID, boardView.user));
                tasksView.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a board to view tasks.", "No Board Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
