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
    public class NaturalPersonService: INaturalPersonService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NaturalPersonService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public async Task<List<NaturalPerson>> GetAllAsync()
        {
            var data = await _unitOfWork.NaturalPerson.GetAllAsync();
            return data.ToList();
        }

        public async Task<NaturalPerson> GetByIdAsync(long id)
        {
            var data = await _unitOfWork.NaturalPerson.GetByIdAsync(id);
            return data;
        }

        public async Task<string> AddAsync(NaturalPerson entity)
        {
            var data = await _unitOfWork.NaturalPerson.AddAsync(entity);
            return data.ToString();
        }

        public async Task<string> UpdateAsync(NaturalPerson entity)
        {
            var data = await _unitOfWork.NaturalPerson.UpdateAsync(entity);
            return data.ToString();
        }

        public async Task<string> DeleteAsync(long id)
        {
            var data = await _unitOfWork.NaturalPerson.DeleteAsync(id);
            return data.ToString();
        }
    }
}
