using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.Model
{
    public class UserModel : NotifiableModelObject
    {
        public string UserName { get; set; }

        public UserModel(BackendModel controller, string username) : base(controller)
        {
        
            this.UserName = username;
        }

    }
}
