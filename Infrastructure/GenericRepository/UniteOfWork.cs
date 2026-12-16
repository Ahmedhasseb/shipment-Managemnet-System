using Applcation.Interface.IRepository;
using Domain.Entites;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.GenericRepository
{
    public class UniteOfWork : IuniteOfWork
    {
        private readonly dbContext _dbContext;
        private IDbContextTransaction _transaction;
        private IMerchantRequestRepository? _merchantRequestRepository;
        private IGenericRepository<Wallet>? _walletRepository;
        private IManagerBranchRepository? _ManagerBranchRepository;

        private IGenericRepository<Branch>? _BranchRepository;
        private IGenericRepository<Location>? _LocationRepository;
        private IGenericRepository<Merchant>? _MerchmentRepository;
        public UniteOfWork(dbContext dbContext) { _dbContext = dbContext; }


        public IMerchantRequestRepository MerchantRequestRepository => _merchantRequestRepository ??= new MerchantRequestRepository(_dbContext);





        public IGenericRepository<Wallet> walletRepository => _walletRepository ??= new Genericrepository<Wallet>(_dbContext);

        public IManagerBranchRepository ManagerBranchRepository => _ManagerBranchRepository ??= new ManagerBranchRepository(_dbContext);

        public IGenericRepository<Branch> BranchRepository => _BranchRepository ??= new Genericrepository<Branch>(_dbContext);

        public IGenericRepository<Location> LocationRepository => _LocationRepository ??= new Genericrepository<Location>(_dbContext);

        public IGenericRepository<Merchant> MerchmentRepository => _MerchmentRepository ??= new Genericrepository<Merchant>(_dbContext);

        IManagerBranchRepository IuniteOfWork.ManagerBranchRepository => _ManagerBranchRepository ??= new ManagerBranchRepository(_dbContext);

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);

        }
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if(_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already active.");
            }
            _transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommiteAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("No active transaction to commit.");
            }
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                await _transaction.CommitAsync(cancellationToken);
            }
            finally

            {

                await _transaction.DisposeAsync();
                _transaction = null;

            }

        }

        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                return;
            }
            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}

