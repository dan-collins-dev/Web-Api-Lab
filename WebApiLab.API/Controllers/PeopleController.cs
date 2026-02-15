using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WebApiLab.API.Models;

namespace WebApiLab.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private List<Person> People {get;} = new List<Person>();

        public PeopleController()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(basePath, "Resources", "64KB.json");
            string jsonFile = System.IO.File.ReadAllText(filePath);
            var peopleData = JsonSerializer.Deserialize<List<Person>>(
              jsonFile,
              new JsonSerializerOptions { PropertyNameCaseInsensitive = true }  
            );

            if (peopleData != null)
            {
                People = peopleData;
            }
        }

        [HttpGet]
        public ActionResult<List<Person>> GetPeople()
        {
            return Ok(People);
        }

        [HttpGet("{id}")]
        public ActionResult<Person> GetPerson(string id)
        {
            var person = People.FirstOrDefault(p => p.Id == id);

            if (person == null)
            {
                return NotFound();
            }

            return Ok(person);
        }
    }
}
