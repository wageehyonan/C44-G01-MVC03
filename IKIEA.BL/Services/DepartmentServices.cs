using IKIEA.DL.Reposatories.DepartmentRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.BL.Services
{
    public class DepartmentServices
    {
        private readonly I_Department_Repo _reposatory;
        public DepartmentServices(I_Department_Repo reposatory)
        
        {
            _reposatory = reposatory;
        
        }
    }
}
