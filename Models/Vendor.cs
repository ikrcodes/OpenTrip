using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class Vendor
    {

        [Required(ErrorMessage = "Please Enter Name")]
        [Display(Name = "Enter Vendor Name")]
        public string Vendor_Name { get; set; }

        [Required(ErrorMessage = "Please Enter Email")]
        [Display(Name = "Enter Vendor Email")]
        public string Vendor_Email { get; set; }

        [Required(ErrorMessage = "Please Enter Mobile")]
        [Display(Name = "Enter Vendor Mobile")]
        public string Vendor_Mobile { get; set; }


        [Required(ErrorMessage = "Please Enter ")]
        [Display(Name = "Enter Vendor Location")]
        public string Vendor_Location { get; set; }


        [Required(ErrorMessage = "Please Enter Adhar")]
        [Display(Name = "Enter Vendor Adhar No")]
        public string Vendor_adhar { get; set; }

        [Required(ErrorMessage = "Please Enter Password")]
        [Display(Name = "Enter Vendor Password")]
        public string Vendor_Password { get; set; }

        [Required(ErrorMessage = "Please Enter Confirm Password")]
        [Display(Name = "Enter Vendor Confirm Password")]
        [Compare("Vendor_Password", ErrorMessage = "Password and Confirm Password not Matched")]
        public string Vendor_Confirm_password { get; set; }

        public string Add_Vendor_Details()
        {
            DatabaseManager db = new DatabaseManager();
            string query1 = "insert into vendors(vname,vemail,vmobile,vlocation,vadhar,vdate,password,Status) values('" + Vendor_Name + "','" + Vendor_Email + "','" + Vendor_Mobile + "','" + Vendor_Location + "','" + Vendor_adhar + "','" + DateTime.Now.ToString() + "','" + Vendor_Password + "', 'yes')";

            string query2 = "insert into login values('" + Vendor_Email + "','" + Vendor_Password + "','vendor','yes')";

            if (DatabaseManager.Insert_Update_Delete(query1) && DatabaseManager.Insert_Update_Delete(query2))
                return "Vendor Registration Done";
            else
                return "Server error";
        }

        public string Vendor_MyProfile_Update(string id)
        {
            string msg = "";
            string query = "update vendors set vname='" + Vendor_Name + "', vemail='" + Vendor_Email + "',vmobile='" + Vendor_Mobile + "' where vemail='" + id + "'";
            if (DatabaseManager.Insert_Update_Delete(query))
                msg = "Profile Updated";
            else
                msg="Profile Updateion Failed";
            return msg;
        }
    }
}