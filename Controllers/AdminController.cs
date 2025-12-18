using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using Tour_Travels.Models;

namespace Tour_Travels.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Dashboard()
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            //count managers
            string cmd1 = "select * from managers";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd1);
            ViewBag.CountManagers = dt.Rows.Count;
            //count Vendors
            string cmd2 = "select * from vendors";
            DataTable dt2 = DatabaseManager.DisplayAllRecords(cmd2);
            ViewBag.CountVendors = dt2.Rows.Count;
            //count Users
            string cmd3 = "select * from users";
            DataTable dt3 = DatabaseManager.DisplayAllRecords(cmd3);
            ViewBag.CountUsers = dt3.Rows.Count;
            //count Tours
            string cmd4 = "select * from destination";
            DataTable dt4 = DatabaseManager.DisplayAllRecords(cmd4);
            ViewBag.CountDestinations = dt4.Rows.Count;
            //count Hotels
            string cmd5 = "select * from Hotel";
            DataTable dt5 = DatabaseManager.DisplayAllRecords(cmd5);
            ViewBag.CountHotels = dt5.Rows.Count;
            //count Bookings
            string cmd6 = "select * from Booking";
            DataTable dt6 = DatabaseManager.DisplayAllRecords(cmd6);
            ViewBag.CountBookings = dt6.Rows.Count;
            //count Queries
            string cmd7 = "select * from contact";
            DataTable dt7 = DatabaseManager.DisplayAllRecords(cmd7);
            ViewBag.CountQueries = dt7.Rows.Count;
            //count feedback
            string cmd8 = "select * from feedback";
            DataTable dt8 = DatabaseManager.DisplayAllRecords(cmd8);
            ViewBag.CountReviews = dt8.Rows.Count;

            return View();

        }
        public ActionResult ViewQueries()
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            Contact cs = new Contact();
            ViewBag.tbl = cs.View_Enquiry();
            return View();
        }
        public ActionResult Managers()
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }
        [HttpPost]
        public ActionResult Managers(Manager m)
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            if (ModelState.IsValid)
            {
                ViewBag.msg = m.Add_Manager();
                ModelState.Clear();
            }
            ViewBag.FormOpen = true;  // Form open rahe
            return View();
        }
        public ActionResult DeleteManager(string mid)
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            string qry = "update managers set status='no' where mid='" + mid + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
            {
                Response.Write("<script>alert('Manager Deleted Successfully')</script>");
            }
            else
            {
                Response.Write("<script>alert('Error Occurred')</script>");
            }
            return RedirectToAction("Managers", "Admin");
        }
        public ActionResult Users()
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            View_Users u = null;
            List<View_Users> lst = new List<View_Users>();
            string qry= "select * from Users where status='yes' order by uid desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    u = new View_Users();
                    u.id=Convert.ToString(dt.Rows[i]["uid"]);
                    u.Name = Convert.ToString(dt.Rows[i]["uname"]);
                    u.Email = Convert.ToString(dt.Rows[i]["uemail"]);
                    u.Phone = Convert.ToString(dt.Rows[i]["umobile"]);
                    u.Gender = Convert.ToString(dt.Rows[i]["gender"]);
                    u.Address = Convert.ToString(dt.Rows[i]["uaddress"]);
                    u.State = Convert.ToString(dt.Rows[i]["state"]);
                    u.District = Convert.ToString(dt.Rows[i]["district"]);
                    u.City = Convert.ToString(dt.Rows[i]["city"]);
                    u.Password = Convert.ToString(dt.Rows[i]["password"]);
                    u.Date = Convert.ToString(dt.Rows[i]["password"]);
                    u.Status = Convert.ToString(dt.Rows[i]["password"]);
                    lst.Add(u);
                }
            }
            return View(lst);
        }
        public ActionResult DeleteUser(string uid)
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            string qry= "update users set status='no' where uid='" + uid + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
            {
                Response.Write("<script>alert('User Deleted Successfully')</script>");
            }
            else
            {
                Response.Write("<script>alert('Error Occurred')</script>");
            }
            return RedirectToAction("Users","Admin");
            return View();
        }
        public ActionResult Vendors()
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            View_Vendors v = null;
            List<View_Vendors> lst = new List<View_Vendors>();
            string qry = "select * from Vendors where status='yes' order by vid desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    v = new View_Vendors();
                    v.Id = Convert.ToString(dt.Rows[i]["vid"]);
                    v.Vendor_Name = Convert.ToString(dt.Rows[i]["vname"]);
                    v.Vendor_Email = Convert.ToString(dt.Rows[i]["vemail"]);
                    v.Vendor_Mobile = Convert.ToString(dt.Rows[i]["vmobile"]);
                    v.Vendor_Location = Convert.ToString(dt.Rows[i]["vlocation"]);
                    v.Vendor_adhar = Convert.ToString(dt.Rows[i]["vadhar"]);
                    v.Vendor_Password = Convert.ToString(dt.Rows[i]["password"]);
                    v.Date = Convert.ToString(dt.Rows[i]["vdate"]);
                    v.Status = Convert.ToString(dt.Rows[i]["status"]);
                    
                    lst.Add(v);
                }
            }
            return View(lst);
        }
        public ActionResult DeleteVendor(string vid)
        {
            if (Session["aid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            string qry = "update vendors set status='no' where vid='" + vid + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
            {
                Response.Write("<script>alert('User Deleted Successfully')</script>");
            }
            else
            {
                Response.Write("<script>alert('Error Occurred')</script>");
            }
            return RedirectToAction("Vendors", "Admin");
        }
    }
}