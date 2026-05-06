using ERP.Data.Models;

namespace ERP.Data.Abstractions
{
    public interface IUnitOfWork
    {
        public Task SaveChangesAsync();
        public IRepository<Product> Product { get; }
        public IRepository<PurchaseOrder> PurchaseOrder { get; }
        public IRepository<PurchaseOrderItem> PurchaseOrderItem { get; }
        public IRepository<Supplier> Supplier { get; }    
        public IRepository<Transaction> Transaction { get; }    
        public IRepository<CompanyAccount> CompanyAccount { get; }    
    }   
}   
