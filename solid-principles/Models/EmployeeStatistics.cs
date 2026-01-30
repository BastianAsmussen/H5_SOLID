namespace solid_principles.models;

public class EmployeeStatistics
{
    private readonly IEmployeeSearchable _emp;

    public EmployeeStatistics(IEmployeeSearchable emp)
    {
        _emp = emp;
    }

    public int CountFemaleManagers()
    {
        return _emp.GetEmployeesByGenderAndPosition(Gender.Female, Position.Manager).Count();
    }

    //private readonly EmployeeManager _empManager; 
    //public EmployeeStatistics(EmployeeManager empManager) 
    //{
    //    _empManager = empManager; 
    //} 
    //public int CountFemaleManagers () => 
    //    _empManager.Employees.Count(emp => emp.Gender == Gender.Female && emp.Position == Position.Manager);
}