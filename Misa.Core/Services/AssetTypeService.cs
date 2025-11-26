using Misa.Core.Entities;
using Misa.Core.Interfaces.Repositories;
using Misa.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Services
{
    public class AssetTypeService : BaseService<AssetType>, IAssetTypeService
    {
        public AssetTypeService(IAssetTypeRepository assetTypeRepository) : base(assetTypeRepository)
        {
        }
    }
}
