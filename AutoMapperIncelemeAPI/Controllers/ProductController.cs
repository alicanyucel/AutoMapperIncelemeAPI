using AutoMapper;
using AutoMapperIncelemeAPI.Dtos;
using AutoMapperIncelemeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoMapperIncelemeAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IMapper mapper) : ControllerBase
{
    [HttpPost]
    public IActionResult CreateProduct([FromBody] CreateProductDto request)
    {
        var product = mapper.Map<Product>(request);
        return Ok(new { Message = "Product created" });
    }

    [HttpPut]
    public IActionResult UpdateProduct([FromBody] UpdateProductDto request)
    {
        var product = mapper.Map<Product>(request);
        return Ok(new { Message = "Product updated" });
    }

}
