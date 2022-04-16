using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fall_Factory.Stages
{
    public class Stage
    {
        public virtual void Clean() { }
        public string Name { get; set; }
        public string Scene { get; set; }
    }
}
