using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.Model
{
    public class BoardsModel : NotifiableModelObject
    {

        public ObservableCollection<BoardModel> UserBoards { get; set; }

        public BoardsModel(BackendModel controller, UserModel u) : base(controller)
        {
            UserBoards = new ObservableCollection<BoardModel>(this.Controller.getUserBoards(u.UserName));

        }


        public void CreateBoard(string email, string boardname)
        {
            try
            {
                BoardModel board = this.Controller.CreateBoard(email, boardname);
                UserBoards.Add(board);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
