using Microsoft.AspNetCore.Mvc;
using CoreAPI.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CoreAPI.Controllers
{
    //[Route("api/[controller]")]
    [Route("EMP")]
    [ApiController]
    public class EMPController : ControllerBase
    {
        EmployeeDB dbobj = new EmployeeDB();
        // GET: api/<EMPController>
        [HttpGet]
        [Route("GetAllTab")]
        public List<Employee> Get()
        {
            return dbobj.SelectDB();
        }
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/<EMPController>/5
        //[HttpGet("{id}")]
        [HttpGet]
        [Route("gettabWithId/{id}")]
        public Employee Get(int id)
        {
            var getEmployee = dbobj.SelectDB().Where(x => x.eid == id).FirstOrDefault();
            return getEmployee;
        }

        // POST api/<EMPController>
        [HttpPost]
        [Route("posttab")]
        public void Post([FromBody] EmployeeDTO objcls)    // id is ai..so add dto class(data transfer object class) to avoid id getting in the form
        {
            dbobj.InsertDB(objcls);
        }

        // PUT api/<EMPController>/5
        //[HttpPut("{id}")]
        [HttpPut]
        [Route("Updatetab /{id}")]
        public void Put([FromBody] Employee objcls)
        {
            dbobj.UpdateDB(objcls);
        }

        // DELETE api/<EMPController>/5
        [HttpDelete]
        // [HttpDelete("{id}")]
        [Route("deletetab/{id}")]
        public void Delete(int id)
        {
            dbobj.DeleteDB(id);
        }
    }
}
