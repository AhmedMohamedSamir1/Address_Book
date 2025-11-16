using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Address_Book.Application.Models;
using Address_Book.Application.Services.MediaService;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Designy.Application.Services.CloudinaryService
{
    public class CloudinaryService : IMediaService
    {
        private readonly Cloudinary _cloudinary;
        public string StorageFolder = "Address_book";
        public CloudinaryService(IOptions<CloudinarySetting> config)
        {

            var account = new Account()
            {
                
                Cloud = config.Value.CloudName,
                ApiKey = config.Value.ApiKey,
                ApiSecret = config.Value.ApiSecret,
            };

            _cloudinary = new Cloudinary(account);
        }


        public async Task<OperationResult<UploadImgResult>> UploadImageAsync(IFormFile file, string? folder=null)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return OperationResult<UploadImgResult>.Fail("file is not valid");

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, file.OpenReadStream()),
                    Folder = folder?? this.StorageFolder
                };

                ImageUploadResult uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if(uploadResult.StatusCode!= HttpStatusCode.OK || uploadResult.Error!=null|| string.IsNullOrEmpty(uploadResult.PublicId) )
                {
                    return OperationResult<UploadImgResult>.Fail($"failed operation: {uploadResult.Error?.Message}");
                }
                return OperationResult<UploadImgResult>.Ok(new() { ImgPublicId = uploadResult.PublicId, ImgUrl = uploadResult.SecureUrl.ToString()}); // full URL to store in DB
            }
            catch(Exception ex) {
                return OperationResult<UploadImgResult>.Fail($"failed operation: {ex.Message}");
            }

            
        }

        public async Task<OperationResult> DeleteImageAsync(string imgPath)
        {
            try
            {
                var deletionParams = new DeletionParams(imgPath);
                DeletionResult deletionResult =  await _cloudinary.DestroyAsync(deletionParams);
                if (deletionResult.StatusCode!= HttpStatusCode.OK)
                {
                    return OperationResult.Fail($"failed operation: {deletionResult.Result}");

                }
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"failed operation: {ex.Message}");
            }

        }
    }
}
