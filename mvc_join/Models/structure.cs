using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mvc_join.Models
{
    public class structure
    {
        public int emp_id { get; set; }
        public string emp_name { get; set; }
        public string emp_salary { get; set; }
        public int dept_id { get; set; }
        public string dept_name { get; set; }
    }
}