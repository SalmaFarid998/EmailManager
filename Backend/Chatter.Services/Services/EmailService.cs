using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatter.Services.Services
{
    public class EmailService
    {
        private readonly IMapper mapper;

        public EmailService(IMapper mapper)
        {
            this.mapper = mapper;
        }
    }
}
