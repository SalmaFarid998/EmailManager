using AutoMapper;
using Chatter.Domain.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatter.Services.AutoMapperProfiles
{
    public class AutoMapperProfiles:Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<EmailMessage, EmailDto>().ReverseMap();
        }
    }
}
