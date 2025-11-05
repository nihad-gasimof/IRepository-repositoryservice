using System;
using System.Collections.Generic;
using System.Text;

namespace LabTask05._11._25
{
    internal class Repository<T> : IRepository<T> where T : IEntity
    {
        List<T> list1 = new List<T>();
        public void Add(T item)
        {
            list1.Add(item);
        }

        public T FindByID(int id)
        {
           return list1.Find(x => x.Id == id);
        }

        public List<T> GetAll()
        {
            return list1; 
        }
        

        public void Remove(int id)
        {
            var finded = list1.Find(x => x.Id == id);
            list1.Remove(finded);
        }
    }
}
