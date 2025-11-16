using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Address_Book.Application.Models;
using Microsoft.AspNetCore.Http;

namespace Address_Book.Application.Services.MediaService
{
    public interface IMediaService
    {
        Task<OperationResult<UploadImgResult>> UploadImageAsync(IFormFile file, string? folder=null);
        Task<OperationResult> DeleteImageAsync(string imgPath);

    }
}
