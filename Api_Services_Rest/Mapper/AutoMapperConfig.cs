using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;

namespace Api_Services_Rest.Mapper
{
    public static class AutoMapperConfig
    {
        public static IMapper Mapper { get; private set; }

        public static void Register()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
                cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
            });

            Mapper = config.CreateMapper();
        }
    }
}
