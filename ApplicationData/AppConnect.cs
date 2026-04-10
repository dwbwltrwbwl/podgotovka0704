using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace podgotovka0704.ApplicationData
{
    class AppConnect
    {
        public static demka_podgotovkaEntities model01;
        public static users CurrentUser { get; set; }
        public static int CurrentRoleId => CurrentUser?.id_role ?? 0;
    }
}
