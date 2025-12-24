using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alex_3._2_2025
{
    internal class Program
    {
        public static Node<RangeNode> CreateRangeList(Node<int> lst)
        {
            Node<RangeNode> rangeLst = null;
            int from, to;
            from = lst.GetValue();
            lst = lst.GetNext();
            to = from;
            while (lst != null && lst.GetValue() == to++)
            {
                to++;
                lst = lst.GetNext();
            }
            rangeLst = new Node<RangeNode> ()
        }

        static void Main(string[] args)
        {
        }
    }
}
