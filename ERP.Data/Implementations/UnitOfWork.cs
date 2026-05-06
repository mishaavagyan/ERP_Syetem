using ERP.Data.Abstractions;
using ERP.Data.Models;

namespace ERP.Data.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ErpSystemContext _context;
        public UnitOfWork(ErpSystemContext context)
        {
            _context = context;
        }
        private IRepository<Product>? _product;
        public IRepository<Product> Product
        {
            get
            {
                _product ??= new Repository<Product>(_context);
                return _product;
            }
        }
        private IRepository<PurchaseOrder>? _purchaseOrder;
        public IRepository<PurchaseOrder> PurchaseOrder
        {
            get
            {
                _purchaseOrder ??= new Repository<PurchaseOrder>(_context);
                return _purchaseOrder;
            }
        }
        private IRepository<PurchaseOrderItem>? _purchaseOrderItem;
        public IRepository<PurchaseOrderItem> PurchaseOrderItem
        {
            get
            {
                _purchaseOrderItem ??= new Repository<PurchaseOrderItem>(_context);
                return _purchaseOrderItem;
            }
        }
        private IRepository<Supplier>? _supplier;
        public IRepository<Supplier> Supplier
        {
            get
            {
                _supplier ??= new Repository<Supplier>(_context);
                return _supplier;
            }
        }

        private IRepository<Transaction>? _transaction;
        public IRepository<Transaction> Transaction
        {
            get
            {
                _transaction ??= new Repository<Transaction>(_context);
                return _transaction;
            }
        }
        private IRepository<CompanyAccount>? _companyAccount;
        public IRepository<CompanyAccount> CompanyAccount
        {
            get
            {
                _companyAccount ??= new Repository<CompanyAccount>(_context);
                return _companyAccount;
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
