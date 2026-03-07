using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
namespace ClassLibrary10
{
    public class SortByAmount: IComparer
    {
        public int Compare(object x, object y)
        {
            Document doc = (Document)x;
            Document doc1 = (Document)y;
            if (doc.Amount < doc1.Amount)
                return -1;
            else if (doc.Amount > doc1.Amount)
                return 1;
            else
                return 0;
        }
    }
}
