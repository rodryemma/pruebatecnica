using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.External
{
    public interface IRestfulApi
    {
        Task<IEnumerable<ObjectResponseDto>> GetAllAsync();
        Task<ObjectResponseDto> GetIdAsync(string id);
        Task<ObjectResponseDto> CreateAsync(ObjectCreateDto objectcreate);
        Task<ObjectResponseDto> UpdateCompleteAsync(string id, ObjectCreateDto objectUpdate);
    }
}
