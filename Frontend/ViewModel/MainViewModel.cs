using Frontend.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.ViewModel
{
    public class MainViewModel : NotifiableObject
    {
        private BackendModel controller;
        private string email;
        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                RaisePropertyChanged("Email");
            }
        }
        private string password;
        public string Password { get { return password; } set { password = value; RaisePropertyChanged("Password"); } }
        private string returnMsg;
        public string ReturnMsg { get { return returnMsg; } set { returnMsg = value; RaisePropertyChanged("ReturnMsg"); } }

        public MainViewModel()
        {
            this.controller = new BackendModel();
            this.email = string.Empty;
            this.password = string.Empty;
            this.returnMsg = string.Empty;
        }

        internal UserModel Login()
        {
            try
            {
                return controller.Login(Email, Password);
            }
            catch (Exception ex)
            {
                ReturnMsg = ex.Message;
                return null;
            }
        }

        internal UserModel Register()
        {
            UserModel result = null;
            try
            {
                result = controller.Register(Email, Password);

            }
            catch (Exception ex)
            {
                ReturnMsg = ex.Message;
            }
            return result;
        }
    }
}
