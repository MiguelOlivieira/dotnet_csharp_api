using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace dotnet_API
{
    [ApiController] //Atributo para identificar um controller
    [Route("api/[controller]")]

    public class UserController : ControllerBase
    {

        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]

        public IActionResult GetById([FromRoute] int id)
        {

            User response = new User
            {
                Id = 1,
                Name = "Miguel",
                Idade = 20
            };
            return Ok(response); //
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredUserJson), StatusCodes.Status201Created)]
        public IActionResult CreateUser([FromBody] RegisterUserRequestJson request)
        {
            var response = new ResponseRegisteredUserJson
            {
                Id = 1,
                Name = request.Name
            };

            return Created(string.Empty, response);
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult UpdateUser([FromRoute] int id,
                                        [FromBody] UpdateUserRequestJson request)
        {
          
            return NoContent();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            return NoContent();
        }

        
        [HttpGet]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        public IActionResult GetAllUsers()
        {

            var response = new List<User>()
            {
                new User {Id= 1, Idade=20, Name="Matheus"},
                new User {Id=2, Idade=92, Name="Roberto"},
            };
                 return Ok(response);
        } 

        [HttpPut("Change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult ChangeUserPassword([FromBody] ChangeUserPasswordRequestJson request)
        {
            return NoContent();
        }
        }

    }
