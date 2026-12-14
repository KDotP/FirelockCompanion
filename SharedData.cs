using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirelockCompanion
{
    internal class SharedData
    {
        public static GameData? gameData { get; set; }
        public static bool Verbose { get; set; } = false;
        public static bool useSubNodes { get; set; } = false;
    }
}
