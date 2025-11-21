using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlareConToolBar.Models
{
    class Light
	{
        public static List<Light> lights = new List<Light>();
        public string? Name { get; private set; }
        public string Ip { get; private set; }
        public string? Room { get; private set; }
        public string?[] Groups { get; private set; }

        public Light(string Name, string Ip, string Room, string[] Groups) 
        {
            this.Name = Name;
            this.Ip = Ip;
            this.Room = Room;
            this.Groups = Groups;
        }
    }
}
