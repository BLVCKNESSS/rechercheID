using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;

namespace BLL
{
    public class PersonneBLL
    {
        private PersonneDAL dal = new PersonneDAL();

      
        public static DataTable ObtenirPersonnes()
        {
            PersonneDAL dal = new PersonneDAL();
            return dal.GetAllPersonnes();
        }

      
        public static DataTable RechercherPersonnes(int id)
        {
            PersonneDAL dal = new PersonneDAL() ;
            return dal.SearchPersonnes(id);
        }
    }
}

