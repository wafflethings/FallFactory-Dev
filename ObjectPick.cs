using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FallFactory
{
    internal class ObjectPick
    {
        public string Name { get; set; }
        public string icon { get; set; }
        public Action OnClick { get; set; }
    }
}
