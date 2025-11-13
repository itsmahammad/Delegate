using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
    {
    public class Filter
        {
        public static List<T> ApplyFilter<T>(List<T> items, Func<T, bool> predicate)
            {
            return items.Where(predicate).ToList();
            }
        }
    }
