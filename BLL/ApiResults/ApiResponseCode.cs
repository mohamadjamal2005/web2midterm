using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.ApiResults
{
    public enum ApiResponseCode
    {
        Success = 200,
        Created = 201,
        NoContent = 204,
        BadRequest = 400,
        NotFound = 404,
        InternalServerError = 500
    }
}
