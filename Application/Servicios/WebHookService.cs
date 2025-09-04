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
    public class WebHookService : IWebHookService
    {
        IWebHook _webHookExternal;

        public WebHookService(IWebHook webHookExternal)
        {
            _webHookExternal = webHookExternal;
        }

        public Task<int> CrearUserService(UserRandomCreateDto userRandomCreate, string header, string valor, string id)
        {
            return _webHookExternal.CrearUser(userRandomCreate, header, valor, id);
        }
    }
}
