using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ConvenioRepository : IConvenioRepository
    {
        private readonly AppDbContext _context;
        public ConvenioRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Convenio>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Convenios.ToListAsync(cancellationToken);
        }
    }
}
