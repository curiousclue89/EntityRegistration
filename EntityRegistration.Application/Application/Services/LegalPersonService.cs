using EntityRegistration.Application.Application.Interfaces;
using EntityRegistration.Application.Application.Interfaces.Services;
using EntityRegistration.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Application.Application.Services
{
    public class LegalPersonService: ILegalPersonService
    {
        private readonly IUnitOfWork _unitOfWork;
        public LegalPersonService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<List<LegalPerson>> GetAllAsync()
        {
            var data = await _unitOfWork.LegalPerson.GetAllAsync();
            return data.ToList();
        }

        public async Task<LegalPerson> GetByIdAsync(long id)
        {
            var data = await _unitOfWork.LegalPerson.GetByIdAsync(id);
            return data;
        }

        public async Task<string> AddAsync(LegalPerson entity)
        {
            var data = await _unitOfWork.LegalPerson.AddAsync(entity);
            return data.ToString();
        }

        public async Task<string> UpdateAsync(LegalPerson entity)
        {
            var data = await _unitOfWork.LegalPerson.UpdateAsync(entity);
            return data.ToString();
        }

        public async Task<string> DeleteAsync(long id)
        {
            var data = await _unitOfWork.LegalPerson.DeleteAsync(id);
            return data.ToString();
        }
    }
}
