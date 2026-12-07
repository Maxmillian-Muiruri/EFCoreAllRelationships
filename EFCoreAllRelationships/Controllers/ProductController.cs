using EFCoreAllRelationships.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace EFCoreAllRelationships.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext appDbContext;

        public ProductController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        [HttpGet]

        public async Task<ActionResult<List<Product>>> Get(int categoryId)
        {
            var products = await appDbContext.Products
                .Where(c => c.CategoryId == categoryId)
                .Include(x => x.Size)
                .Include(x => x.Colors).ToListAsync();
            return products;
        }


        //[HttpGet("productId:int")]

        //public async Task<ActionResult<Size>> GetproductSize(int productId)
        //{
        //    var Size = await appDbContext.Sizes.FirstOrDefaultAsync((p => p.ProductId == productId));
        //    return Size;
        //}
    }
}
 