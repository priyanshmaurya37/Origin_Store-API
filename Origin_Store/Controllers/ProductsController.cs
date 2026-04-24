using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Origin_Store.Models;
using Origin_Store.Servies;
using System.Threading.Tasks;
using Origin_Store.Servies;
    

namespace Origin_Store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        DatabaseConnection con;
        ImageServies imageServies;
        public ProductsController(DatabaseConnection con, ImageServies imageServies)
        {
            this.con = con;
            this.imageServies = imageServies;
        }

        // add priduct to the database
        //[HttpPost]
        //public async Task<IActionResult> ProductAdd(IFormFile file)
        //{
        //   string imageurl= await imageServies.UploadImage(file);
        //    return Ok(imageurl);

        //}

        // Add Product with image upload

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromForm] Products data, IFormFile image)
        {
            try
            {
                var imagedata = await imageServies.UploadImage(image);

                data.image = imagedata[0];
                data.imageid = imagedata[1];
                con.Products.Add(data);
                con.SaveChanges();

                ResponseSchema res = new ResponseSchema
                {
                    Status = "Success",
                    Message = "Add List all Products",
                    Data = data

                };

                return Ok(res);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // All Product Data show

        [HttpGet]
        public IActionResult ShowProducts()
        {
            try
            {
                var data = con.Products.ToList();
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Show single Data
        [HttpGet("{id}")]
        public IActionResult SingleData(int id)
        {
            try
            {
                var product = con.Products.Find(id);
                if(product == null)
                {
                    return NotFound("User Not Found");
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Delete 
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                var product = con.Products.Find(id);
                if(product == null)
                {
                    return BadRequest("Product not found");
                }
                if(product.imageid != null)
                {
                    // Deleting image from cloud
                    var res = imageServies.deleteImage(product.imageid);
                }
  
                // deleting image from data the database
                con.Products.Remove(product);
                con.SaveChanges();

                // snding response to fornted
                ResponseSchema response = new ResponseSchema
                {
                    Status = "Success",
                    Message = "Product Delete successfully",
                    Data = null
                };
                return Ok(response);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Update Product data
        [HttpPut]
        public async Task<IActionResult> UpdateProduct([FromForm] Products data, IFormFile? image)
        {
            try
            {
                var product = con.Products.Find(data.id);
                if (product == null)
                {
                    return NotFound("Product not found");
                }
                product.name = data.name;
                product.description = data.description;
                product.category = data.category;
                product.price = data.price;
                product.quantity = data.quantity;
                if (image != null && image.Length > 0)
                {
                    if (product.imageid != null)
                    {
                        var res = imageServies.deleteImage(product.imageid);
                    }
                    var imagedata = await imageServies.UploadImage(image);

                    product.image = imagedata[0];
                    product.imageid = imagedata[1];
                }
                con.SaveChanges();
                return Ok(product);
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
