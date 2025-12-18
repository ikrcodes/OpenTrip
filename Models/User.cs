using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class User
    {
        [Required(ErrorMessage ="please enter your name")]
        [Display(Name ="Enter Your Name")]
        [MinLength(3,ErrorMessage ="enter name atleast 3 letters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "please enter your email")]
        [Display(Name = "Enter Your Email")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[A-Za-z]{2,}$",ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "please enter your mobile number")]
        [Display(Name = "Enter Your Phone Number")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^[6-9]\d{9}$",ErrorMessage = "Please enter a valid 10-digit mobile number")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "please enter your Password")]
        [Display(Name = "Enter Your Password")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8}",ErrorMessage = "Password must be 8 with upper, lower, number and special character")]
        public string Password { get; set; }
        [Required(ErrorMessage = "please Confirm your Password")]
        [Display(Name = "Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Password and Confirm Password not Matched")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "please choose gender")]
        [Display(Name = "Choose Gender")]
        public string Gender { get; set; }
        [Required(ErrorMessage = "please enter your address")]
        [Display(Name = "Enter Address")]
        public string Address { get; set; }
        [Required(ErrorMessage = "please enter state")]
        [Display(Name = "Enter State")]
        public string State { get; set; }
        [Required(ErrorMessage = "please enter district")]
        [Display(Name = "Enter District")]
        public string District {  get; set; }
        [Required(ErrorMessage = "please enter your city name")]
        [Display(Name = "Enter city name")]
        public string City { get; set; }

        public string Register()
        {
            string msg = "";
            string qry1 = "insert into users(uname,uemail,umobile,gender,uaddress,state,district,city,password,udate,status) values('"+Name+"','"+Email+"','"+Phone+"','"+Gender+"','"+Address+"','"+State+"','"+District+"','"+City+"','"+Password+"','"+DateTime.Now.ToString()+"','yes')";
            string qry2 = "insert into login values('" + Email + "','" + Password + "','user','yes')";
            if (DatabaseManager.Insert_Update_Delete(qry1) && DatabaseManager.Insert_Update_Delete(qry2))
                msg = "User Registered Successfully!";
            else
                msg = "User Registeration failed";
            return msg;
        }
    }
}