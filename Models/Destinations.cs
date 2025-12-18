using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace Tour_Travels.Models
{
    public class Destinations
    {
        [Required(ErrorMessage = "Destination Name is required")]
        [Display(Name ="Enter Destination Name")]
        public string Destination_Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Write Description")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Display(Name = "Enter Price")]
        public string Price { get; set; }
        [Required(ErrorMessage = "Duration is required")]
        [Display(Name = "Destination Duration in days")]
        public string Destination_Duration { get; set; }
        [Required(ErrorMessage = "location is required")]
        [Display(Name = "Enter Destination Location")]
        public string Destination_Location { get; set; }
        [Required(ErrorMessage = "Destination state is required")]
        [Display(Name = "Destination State")]
        public string Destination_State { get; set; }
        [Required(ErrorMessage = "photo is required")]
        [Display(Name = "Choose Destination Photo")]
        public HttpPostedFileBase Pic { get; set; }

        public string Add_Destination(string vendorid)
        {
            string msg = "";
            string qry = "insert into destination(vendorid,dname,description,dprice,dduration,location,state,pic,date,status) values('" + vendorid + "','" + Destination_Name + "','" + Description + "','"+Price+"','" +Destination_Duration+"','"+Destination_Location+"','"+Destination_State+"','"+Pic.FileName+"','"+DateTime.Now.ToString()+"','yes')";
            if(DatabaseManager.Insert_Update_Delete(qry))
                msg="Destination Added Successfully!";
            else 
                msg="Failed to add Destination!";
            return msg;
        }
        
    }
}