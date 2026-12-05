using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace DBLab4Assignment
{
    public class Controller
    {
        DBManager dbMan;
        public Controller() 
        {
            dbMan = new DBManager();
        }

        public int InsertDependent(int ESSN, string DepName, string sex, string BDate, string Relationship)
        {
            string query = $"INSERT INTO DEPENDENT VALUES({ESSN},'{DepName}',{sex},{BDate},{Relationship});";
            return dbMan.ExecuteNonQuery(query);
        }
        public DataTable SelectEmployee(int ssn)
        {
            return dbMan.ExecuteReader($"Select Fname, Minit, Lname, Salary, Dno from employee where SSN='{ssn}'");
        }
        public int UpdateEmpolyee(int ssn,string Fname, string Lname, string Minit, int salary) 
        {
            return dbMan.ExecuteNonQuery($"update employee set Fname='{Fname}', Lname='{Lname}', Minit='{Minit}', salary={salary} where SSN={ssn};");
        }
        public int DeleteDependent(int ssn, string name) 
        {
            return dbMan.ExecuteNonQuery($"delete from dependent where essn={ssn} and Dependent_name='{name}';");
        }
        public DataTable SelectSalaries(string location)
        {
            return dbMan.ExecuteReader($"select e.salary from employee e, Dept_Locations d where e.Dno=d.Dnumber and d.Dlocation='{location}';");
        }
        public DataTable SelectDepnameSalaryName(string location)
        {
            return dbMan.ExecuteReader($"select salary,Fname,Lname,Minit,Dname from employee e, Dept_Locations d, Department dep where e.Dno=d.Dnumber and d.Dnumber=dep.Dnumber and d.Dlocation='{location}';");
        }
    }
}
