#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.Response
{
    [ExcludeFromCodeCoverage]
    public class ServiceResponse
    {
        public bool Flag { get; set; }
        public string? Message { get; set; }
        public ServiceResponse(bool status, string message)
        {
            Flag = status;
            Message = message;
        }
    }
}
