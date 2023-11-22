using EntityRegistration.Api.Models;
using EntityRegistration.Application.Application.Interfaces.Services;
using EntityRegistration.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Data.SqlClient;

namespace EntityRegistration.Api.Controllers
{
    public class NaturalPersonController: BaseController
    {
        private readonly INaturalPersonService _personService;

        public NaturalPersonController(INaturalPersonService personService)
        {
            _personService = personService;
        }

        [HttpGet]
        public async Task<ApiResponse<List<NaturalPerson>>> GetAll()
        {
            var apiResponse = new ApiResponse<List<NaturalPerson>>();

            try
            {
                var data = await _personService.GetAllAsync();
                apiResponse.Success = true;
                apiResponse.Result = data.ToList();
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }

            return apiResponse;
        }

        [HttpGet("{id}")]
        public async Task<ApiResponse<NaturalPerson>> GetById(int id)
        {

            var apiResponse = new ApiResponse<NaturalPerson>();

            try
            {
                var data = await _personService.GetByIdAsync(id);
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }

            return apiResponse;
        }

        [HttpPost]
        public async Task<ApiResponse<string>> Add(NaturalPerson person)
        {
            var apiResponse = new ApiResponse<string>();

            try
            {
                var data = await _personService.AddAsync(person);
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }

            return apiResponse;
        }

        [HttpPut]
        public async Task<ApiResponse<string>> Update(NaturalPerson person)
        {
            var apiResponse = new ApiResponse<string>();

            try
            {
                var data = await _personService.UpdateAsync(person);
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }

            return apiResponse;
        }

        [HttpDelete]
        public async Task<ApiResponse<string>> Delete(int id)
        {
            var apiResponse = new ApiResponse<string>();

            try
            {
                var data = await _personService.DeleteAsync(id);
                apiResponse.Success = true;
                apiResponse.Result = data;
            }
            catch (SqlException ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }
            catch (Exception ex)
            {
                apiResponse.Success = false;
                apiResponse.Message = ex.Message;
            }

            return apiResponse;
        }
    }
}
