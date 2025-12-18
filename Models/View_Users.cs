using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class View_Users
    {
        public string id { get; set; }
        public string Name { get; set; }
        
        public string Email { get; set; }
        
        public string Phone { get; set; }
       
        public string Password { get; set; }
        
        public string Gender { get; set; }
        
        public string Address { get; set; }
        
        public string State { get; set; }
       
        public string District { get; set; }
        
        public string City { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }
        public string Pic { get; set; }
    }
}