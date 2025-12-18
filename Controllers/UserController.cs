using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tour_Travels.Models;

namespace Tour_Travels.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Profile()
        {
            string userid= Convert.ToString(Session["uid"]);
            if (userid == null||userid=="")
            {
                return RedirectToAction("Login", "Home");
            }

            View_Users v = new View_Users();
            
            string qry = "select * from Users where uemail='" + userid+ "'";
            DatabaseManager db = new DatabaseManager();
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                v.id = Convert.ToString(dt.Rows[0]["uid"]);
                v.Name = Convert.ToString(dt.Rows[0]["uname"]);
                v.Email = Convert.ToString(dt.Rows[0]["uemail"]);
                v.Phone = Convert.ToString(dt.Rows[0]["umobile"]);
                v.Gender = Convert.ToString(dt.Rows[0]["gender"]);
                v.Address = Convert.ToString(dt.Rows[0]["uaddress"]);
                v.State = Convert.ToString(dt.Rows[0]["state"]);
                v.District = Convert.ToString(dt.Rows[0]["district"]);
                v.City = Convert.ToString(dt.Rows[0]["city"]);
                v.Password = Convert.ToString(dt.Rows[0]["password"]);
                v.Status = Convert.ToString(dt.Rows[0]["status"]);
                v.Date = Convert.ToString(dt.Rows[0]["udate"]);
                v.Pic = Convert.ToString(dt.Rows[0]["pic"]);
                Session["pic"] = v.Pic;
                Session["uname"] = v.Name;
            }
            return View(v);
        }
        public ActionResult UpdateProfile()
        {
            string userid = Convert.ToString(Session["uid"]);
            if (userid == null || userid == "")
            {
                return RedirectToAction("Login", "Home");
            }

            User v = new User();

            string qry = "select * from Users where uemail='" + userid + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                v.Name = Convert.ToString(dt.Rows[0]["uname"]);
                v.Email = Convert.ToString(dt.Rows[0]["uemail"]);
                v.Phone = Convert.ToString(dt.Rows[0]["umobile"]);
                v.Gender = Convert.ToString(dt.Rows[0]["gender"]);
                v.Address = Convert.ToString(dt.Rows[0]["uaddress"]);
                v.State = Convert.ToString(dt.Rows[0]["state"]);
                v.District = Convert.ToString(dt.Rows[0]["district"]);
                v.City = Convert.ToString(dt.Rows[0]["city"]);
            }
            return View(v);
        }
        [HttpPost]
        public ActionResult UpdateProfile(User u)
        {
            string userid = Convert.ToString(Session["uid"]);
            if (userid == null || userid == "")
            {
                return RedirectToAction("Login", "Home");
            }
            string qry = "update Users set uname='" + u.Name + "',umobile='" +u.Phone+ "',gender='" +u.Gender + "',uaddress='" + u.Address + "',state='" + u.State + "',district='" + u.District + "',city='" + u.City + "' where uemail='" + userid + "'";
            if(DatabaseManager.Insert_Update_Delete(qry)){
                ViewBag.Msg = "Profile Updated Successfully";
                return RedirectToAction("Profile", "User");
            }
            else
            {
                               ViewBag.Msg = "Error in Updation";
            
            }
            return View();
        }
        public ActionResult RateUs()
        {
            return View();
        }
        [HttpPost]
        public JsonResult RateUs(int star, string msg)
        {
            string res = null;
            string userid = Convert.ToString(Session["uid"]);
            if(userid == null || userid == "")
            {
                RedirectToAction("Login", "Home");
            }
            string qry = "insert into feedback values('" + userid + "'," + star + ",'" + msg + "','"+DateTime.Now.ToString()+"')";
            if (DatabaseManager.Insert_Update_Delete(qry))
            {
                res= "Thank you for your feedback!";
            }
            else
            {
                res= "Error in submitting feedback. Please try again.";
            }
            return Json(res, JsonRequestBehavior.AllowGet);
        }
    }
}