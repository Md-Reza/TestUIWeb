namespace WebTestProgram.ViewModel
{
    public class EmployeeViewModel
    {
        public int EmployeeID { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public int DepartmentID { get; set; }
        public DepartmentViewModel DepartmentViewModel { get; set; }
        public string Designation { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class EmployeeSalaryRankViewModel : EmployeeViewModel
    {
        public int SalaryRank { get; set; }
    }
}
