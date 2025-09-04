using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IRestfulApiService
    {
        Task<IEnumerable<ObjectResponseDto>> GetAllAsyncService();
        Task<ObjectResponseDto> GetIdAsyncService(string id);
        Task<ObjectResponseDto> CreateAsyncService(ObjectCreateDto objectcreate);
        Task<ObjectResponseDto> UpdateCompleteAsyncService(string id, ObjectCreateDto objectUpdate);
    }
}
