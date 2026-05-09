using AutoMapper;
using WordsHunter.Application.DTOs.DictionaryDto;
using WordsHunter.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordsHunter.Application.Mapping
{
    public class DictionaryProfile : Profile
    {
        public DictionaryProfile()
        {
            CreateMap<UserDictionary, DictionaryResponse>()
                .ForMember(dest => dest.Confidences, opt => opt.MapFrom(src => src.DictionaryWordConfidences));
        }
    }
}
