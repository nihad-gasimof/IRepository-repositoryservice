using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace LabTask05._11._25
{
    internal interface IRepository<T>  where T : IEntity
    {
         void Add(T item);
        void Remove(int id);

        public List<T> GetAll();

        public T FindByID(int id);
        
    }
}
