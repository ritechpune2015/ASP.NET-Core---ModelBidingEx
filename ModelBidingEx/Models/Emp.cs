using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace ModelBidingEx.Models
{
	public class Emp
	{
		public Int64 EmpID { get; set; }
		public string EmpName { get; set; }
		public string DeptName { get; set; }
		public string EmailID { get; set; }
		public string MobileNo { get; set; }
		public decimal Salary { get; set; }
	}
}
