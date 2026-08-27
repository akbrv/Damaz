using AutoMapper;
using Damaz.DTOs.Category;
using Damaz.DTOs.City;
using Damaz.DTOs.Listing;
using Damaz.DTOs.ListingImage;
using Damaz.Models;

namespace Damaz.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category Mappings
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            // City Mappings
            CreateMap<City, CityDto>();
            CreateMap<CreateCityDto, City>();
            CreateMap<UpdateCityDto, City>();

            // Listing Mappings
            CreateMap<Listing, ListingDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.Name : null))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ListingImages))
                // YENİ ƏLAVƏ: User obyektindən FullName və PhoneNumber-i birbaşa mapping edirik
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.User != null ? src.User.PhoneNumber : null));

            CreateMap<CreateListingDto, Listing>();
            CreateMap<UpdateListingDto, Listing>();

            // ListingImage Mappings
            CreateMap<ListingImage, ListingImageDto>();
            CreateMap<CreateListingImageDto, ListingImage>();
        }
    }
}