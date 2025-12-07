using AutoMapper;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AutoMapperConfig
    {
        private static IMapper mapper;
        public static IMapper Mapper
        {
            get
            {
                if (mapper == null)
                {
                    throw new Exception("Automapper is not started.");
                }
                return mapper; 
            }
        }

        public static void Initialize()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Todo, TodoDTO>()
                    .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            }, null);
            mapper = config.CreateMapper();
        }
        
    }
}
