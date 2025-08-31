using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAOs
{
    internal class BoardMembersDAO
    {
        private BoardMembersController boardMembersController;
        private bool isPersisted;
        public bool IsPersisted
        {
            get { return isPersisted; }
            set
            {
                isPersisted = value;
            }
        }
        private int boardId;
        public int BoardId
        {
            get { return boardId; }
            set
            {
                boardId = value;
            }
        }
        private string member;

        public string Member
        {
            get { return member; }
            set
            {
                member = value;
            }
        }
        public BoardMembersDAO(int board, string member, bool isper)
        {
            boardMembersController = new BoardMembersController();
            this.boardId = board;
            this.member = member;
            isPersisted = isper;
            if (isPersisted==false) { PersistMember(); }
        }
        /// <summary>
        /// this function add's member to the BoardMembers Table and sets ispersisted to true
        /// </summary>
        public void PersistMember()
        {
            boardMembersController.InsertMember(this);
            isPersisted = true; 
        }
        /// <summary>
        /// this function deletes the member from the BoardMembers and sets ispersisted to false
        /// </summary>
        public void DeleteMember()
        {
            boardMembersController.DeleteMember(this);
            isPersisted = false;
        }
    }
}
