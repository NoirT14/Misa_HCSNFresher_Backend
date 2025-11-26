using Microsoft.Extensions.Configuration;
using Misa.Core.Entities;
using Misa.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Infrastructure.Repositories
{
    public class AssetTypeRepository : BaseRepository<AssetType>, IAssetTypeRepository
    {
        public AssetTypeRepository(IConfiguration configuration) : base(configuration)
        {
        }
    }
}
