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
    public class RandomUserService : IRandomUserService
    {
        IRandomUser _randomUser;

        public RandomUserService(IRandomUser randomUser)
        {
            _randomUser = randomUser;
        }

        public Task<UserRandomResponseDto> GetUserRandomService()
        {
            return _randomUser.GetUserRandom();
        }
    }
}
