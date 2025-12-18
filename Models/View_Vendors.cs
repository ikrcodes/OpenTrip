using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class View_Vendors
    {
        public string Id { get; set; }
        public string Vendor_Name { get; set; }
        public string Vendor_Email { get; set; }
        public string Vendor_Mobile { get; set; }
        public string Vendor_Location { get; set; }
        public string Vendor_adhar { get; set; }
        public string Vendor_Password { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }

    }
}