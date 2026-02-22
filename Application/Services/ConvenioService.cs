using Application.DTOs.Responses;
using Application.Services.Interfaces;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ConvenioService : IConvenioService
    {
        public readonly IConvenioRepository _convenioRepository;
        public ConvenioService(IConvenioRepository convenioRepository)
        {
            _convenioRepository = convenioRepository;
        }

        public async Task<IReadOnlyCollection<ConvenioResponse>> GetAllConvenios(CancellationToken cancellationToken)
        {
            var convenios = await _convenioRepository.GetAllAsync(cancellationToken);
            return convenios.Select(c => new ConvenioResponse
            {
                Id = c.Id,
                Nome = c.Nome,
                Descricao = c.Descricao,
                Ativo = c.Ativo 
            }).ToList();
        }
    }

}


