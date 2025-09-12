using AutoMapper;
using AutoMappering.Models;
using Microsoft.AspNetCore.Mvc;


namespace AutoMapperIntro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMapper _mapper;
        public EmployeeController(IMapper mapper)
        {
            _mapper = mapper;
        }
        private List<Emp> empList = new List<Emp>()
        {
            new Emp(){Id=1,Name="Ravindra",Age=35,Email="Ravindra@gmail.com",Gender="Male",Salary=3000,SecurityNumber="123@Ravindra" },
            new Emp(){Id=2,Name="Narendra",Age=35,Email="Narendra@gmail.com",Gender="Male",Salary=4000,SecurityNumber="123@Narendra" }
        };

        [HttpGet]
        public ActionResult<List<EmpDTO>> getEmployees()
        {
            List<EmpDTO> employeeDTOs = _mapper.Map<List<EmpDTO>>(empList);

            //foreach (Employee employee in empList)
            //{
            //    EmployeeDTO emp = new EmployeeDTO()
            //    {
            //        Id=employee.Id,
            //        Name=employee.Name,
            //        Gender=employee.Gender,
            //        Age=employee.Age,
            //        Email = employee.Email,
            //    };
            //    employeeDTOs.Add(emp); 
            //}
            Console.WriteLine("Automatter");
            return Ok(employeeDTOs);
        }

        [HttpPost]
        public ActionResult<EmpDTO> AddEmployee(EmpDTO employeeDTO)
        {
            Emp emp = _mapper.Map<Emp>(employeeDTO);
            emp.Salary = 500;
            emp.SecurityNumber = "123@AAA";
            //{
            //    Id = employeeDTO.Id,
            //    Name = employeeDTO.Name,
            //    Age = employeeDTO.Age,
            //    Email = employeeDTO.Email,
            //    Gender = employeeDTO.Gender,
            //    Salary = 5000,
            //    SecurityNumber="123@Jaanu"
            //};
            empList.Add(emp);
            return Ok(emp);
        }
    }
}
