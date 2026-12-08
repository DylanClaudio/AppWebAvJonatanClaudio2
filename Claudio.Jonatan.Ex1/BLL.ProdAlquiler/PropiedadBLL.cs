using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace BLL.ProdAlquiler
{
    public class PropiedadBLL
    {
        private string connectionString;

        public PropiedadBLL(string connString)
        {
            connectionString = connString;
        }

        public DataTable Read()
        {
            return new DAL.ProdAlquiler.PropiedadDAL(connectionString).Read();
        }

        public int Save(EntityLayer.ProdAlquiler.Propiedad p)
        {
            return new DAL.ProdAlquiler.PropiedadDAL(connectionString).Save(p);
        }

        public int Update(EntityLayer.ProdAlquiler.Propiedad p)
        {
            return new DAL.ProdAlquiler.PropiedadDAL(connectionString).Update(p);
        }

        public int Delete(int id)
        {
            return new DAL.ProdAlquiler.PropiedadDAL(connectionString).Delete(id);
        }
    }
}
