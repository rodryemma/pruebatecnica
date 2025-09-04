using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Servicios
{
    public class RestfulApiService : IRestfulApiService
    {
        IRestfulApi _restfulApi;

        public RestfulApiService(IRestfulApi restfulApi)
        {
            _restfulApi = restfulApi;
        }

        public Task<IEnumerable<ObjectResponseDto>> GetAllAsyncService()
        {
            return _restfulApi.GetAllAsync();
        }

        public Task<ObjectResponseDto> GetIdAsyncService(string id)
        {
            return _restfulApi.GetIdAsync(id);
        }

        public Task<ObjectResponseDto> CreateAsyncService(ObjectCreateDto objectcreate)
        {
            return _restfulApi.CreateAsync(objectcreate);
        }

        public Task<ObjectResponseDto> UpdateCompleteAsyncService(string id, ObjectCreateDto objectUpdate)
        {
            return _restfulApi.UpdateCompleteAsync(id, objectUpdate);
        }
    }
}
