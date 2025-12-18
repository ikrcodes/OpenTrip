using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class Manager
    {
        [Required(ErrorMessage = "Please Enter Name")]
        [Display(Name = "Enter Manager Name")]
        public string Manager_Name { get; set; }

        // ---------------- EMAIL ----------------
        [Required(ErrorMessage = "Please Enter Email")]
        [Display(Name = "Enter Manager Email")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            ErrorMessage = "Please Enter a Valid Email")]
        public string Manager_Email { get; set; }

        // ---------------- MOBILE ----------------
        [Required(ErrorMessage = "Please Enter Mobile")]
        [Display(Name = "Enter Manager Mobile")]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Please Enter a Valid 10-digit Mobile Number")]
        public string Manager_Mobile { get; set; }

        // ---------------- PASSWORD ----------------
        [Required(ErrorMessage = "Please Enter Password")]
        [Display(Name = "Create Password")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must contain at least 8 characters, including Uppercase, Lowercase, Number, and Special character")]
        public string Manager_Password { get; set; }

        // ---------------- CONFIRM PASSWORD ----------------
        [Required(ErrorMessage = "Please Enter Confirm Password")]
        [Display(Name = "Confirm Password")]
        [Compare("Manager_Password", ErrorMessage = "Password and Confirm Password do not match")]
        public string Manager_Confirm_password { get; set; }

        public string Add_Manager()
        {
            string query1 = "insert into managers(mname,memail,mmobile,password,mdate,status) values('" + Manager_Name + "','" + Manager_Email + "','" + Manager_Mobile + "','" + Manager_Password + "','" + DateTime.Now.ToString() + "', 'yes')";
            string query2 = "insert into login values('" + Manager_Email + "','" + Manager_Password + "','manager','yes')";
            if (DatabaseManager.Insert_Update_Delete(query1) && DatabaseManager.Insert_Update_Delete(query2))
                return "Manager Registration Done";
            else
                return "Server error";
        }
    }
}