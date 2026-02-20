using ASP.NET_imtahan_Project.DTO.Customers;
using ASP.NET_imtahan_Project.DTO.InvoiceRows;
using ASP.NET_imtahan_Project.DTO.Invoices;
using ASP.NET_imtahan_Project.Models;
using AutoMapper;

namespace ASP.NET_imtahan_Project.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Customer mapping
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();

        // InvoiceRow mapping
        CreateMap<InvoiceRow, InvoiceRowDto>()
            .ForMember(dest => dest.Sum, opt => opt.MapFrom(src => src.Sum));
        CreateMap<CreateInvoiceRowDto, InvoiceRow>();

        // Invoice mapping
        CreateMap<Invoice, InvoiceDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => src.Rows));

        CreateMap<CreateInvoiceDto, Invoice>()
            .ForMember(dest => dest.Rows, opt => opt.Ignore())
            .ForMember(dest => dest.TotalSum, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore());

        CreateMap<UpdateInvoiceDto, Invoice>()
            .ForMember(dest => dest.Rows, opt => opt.Ignore())
            .ForMember(dest => dest.TotalSum, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore());
    }
}
