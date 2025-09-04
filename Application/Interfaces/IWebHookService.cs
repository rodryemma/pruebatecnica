using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IWebHookService
    {
        Task<int> CrearUserService(UserRandomCreateDto userRandomCreate, string header, string valor, string id);
    }
}
