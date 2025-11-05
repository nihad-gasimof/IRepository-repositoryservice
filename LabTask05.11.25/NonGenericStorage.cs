using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LabTask05._11._25
{
    internal class NonGenericStorage
    {
        ArrayList list2 = new ArrayList();  
        public void Add(object item)
        {
            list2.Add(item);
        }
        public void GetAll()
        {
            foreach(var item in list2)
            {
                Console.WriteLine(item);
            }
        }
    }
}
