using Frontend.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Frontend.ViewModel
{
    public class BoardViewModel : NotifiableObject
    {   
        public BoardsModel BoardsModel { get; set; }
        private BackendModel controller;
        public UserModel user;
        private BoardModel selectedBoard;

        /// <summary>
        /// //enabling/disabling forward functionality
        /// </summary>
        private bool _enableForward = false;
        public bool EnableForward
        {
            get => _enableForward;
            private set
            {
                _enableForward = value;
                RaisePropertyChanged("EnableForward");
            }
        }


        /// <summary>
        ///  //display messages
        /// </summary>
        private string messsage;
        public string Message
        {
            get { return messsage; }
            set
            {
                messsage = value;
                RaisePropertyChanged("Message");
            }
        }

        /// <summary>
        /// //board details
        /// </summary>
        private string owner;
        public string Owner { get { return owner; } set
            {
                owner = value;
                RaisePropertyChanged("Owner");
            } }
        private int Id;
        public int ID { get { return Id; } set
            {
                Id = value;
                RaisePropertyChanged("ID");
            } }
        private string boardName;
        public string BoardName
        {
            get { return boardName; }
            set
            {
                boardName = value;
                RaisePropertyChanged("BoardName");
            }
        }


        /// <summary>
        /// //currently selected board 
        /// </summary>
        public BoardModel SelectedBoard
        {
            get { return selectedBoard; }
            set
            {
                selectedBoard = value;
                EnableForward = value != null;
                RaisePropertyChanged("SelectedBoard");
            }
        }

       
        public BoardViewModel(UserModel u)
        {
            this.user = u;
            this.controller = user.Controller;
            this.owner = user.UserName;
            this.BoardsModel = new BoardsModel(user.Controller, u);

        }
        internal void CreateBoard()
        {
            try
            {
               BoardModel s =controller.CreateBoard(user.UserName, BoardName);
                BoardsModel.UserBoards.Add(s);
                Message = " board Created succesfully";
            }
            catch (Exception e)
            {
                Message = e.Message;
            }

        }

        internal void Logout()
        {
            try
            {
                controller.Logout(user.UserName);

            }
            catch (Exception e) { Message = e.Message; }
        }

        internal void DeleteBoard(BoardModel board)
        {
            try
            {
                controller.DeleteBoard(user.UserName, board.BoardName);
                BoardsModel.UserBoards.Remove(board);
                Message = "Board deleted successfully.";
            }
            catch (Exception e)
            {
                Message = e.Message;
            }
        }
    }
}
