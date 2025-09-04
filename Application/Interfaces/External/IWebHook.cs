using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.External
{
    public interface IWebHook
    {
        Task<int> CrearUser(UserRandomCreateDto userRandomCreate, string header, string valor, string id);
    }
}
