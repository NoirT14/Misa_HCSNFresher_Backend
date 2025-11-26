using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Misa.Core.Entities;
using Misa.Core.Interfaces.Services;

namespace QuanLyTaiSan_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetTypeController : BaseController<AssetType>
    {
        public AssetTypeController(IAssetTypeService assetTypeService) : base(assetTypeService) { }
    }
}
