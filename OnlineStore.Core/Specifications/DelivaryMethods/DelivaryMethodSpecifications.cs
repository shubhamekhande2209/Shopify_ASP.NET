using OnlineStore.Core.Entities.OrderEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.Specifications.DelivaryMethods
{
    public class DelivaryMethodSpecifications : BaseSpecifications<DelivaryMethod,int>
    {
        public DelivaryMethodSpecifications(int id):base(p=>p.Id==id)
        {
            
        }
        public DelivaryMethodSpecifications()
        {
            
        }
    }
}
