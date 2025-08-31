using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.Model
{ 
        public abstract class NotifiableModelObject : NotifiableObject
        {
  
            private BackendModel controller;
            public BackendModel Controller { get { return controller; } }

            public NotifiableModelObject(BackendModel controller)
            {
                this.controller = controller;
            }
        }
    }



