using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Tour_Travels.Models;


namespace Tour_Travels.Controllers
{
    public class ManagerController : Controller
    {
        // GET: Manager
        public ActionResult Dashboard()
        {
            if (Session["mid"] == null)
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
        public ActionResult Add_Vendor()
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            //
            string tbl = "";
            string query = "select * from  Vendors";
            DataTable dt = DatabaseManager.DisplayAllRecords(query);
            if (dt.Rows.Count > 0)
            {


                tbl += "<table class='table table-responsive'>";
                tbl += "<tr style='background:orangered;color:white'><th>Id</th><th>Name</th><th>Email</th><th>Mobile</th><th>Location</th><th>Adhar</th><th>Date</th><th>Delete</th><th>Action</th></th>";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tbl += "<tr><td>" + dt.Rows[i]["vid"] + "</td><td>" + dt.Rows[i]["vname"] + "</td><td>" + dt.Rows[i]["vemail"] + "</td><td>" + dt.Rows[i]["vmobile"] + "</td><td>" + dt.Rows[i]["vlocation"] + "</td><td>" + dt.Rows[i]["vadhar"] + "</td><td>" + dt.Rows[i]["vdate"] + "</td><td><a href='/Manager/DeleteNotification?del=" + @dt.Rows[i]["vid"] + "' class='btn btn-info text-light'>Delete</a></td><td><a href='/Manager/UpdateNotification?up=" + @dt.Rows[i]["vid"] + "' class ='btn btn-warning text-light'>Edit</a></td></tr>";
                }

                tbl += "</table>";
                ViewBag.show = tbl;
            }


            //
            return View();
        }
        [HttpPost]
        public ActionResult Add_Vendor(Vendor v)
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                ViewBag.msg = v.Add_Vendor_Details();
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult ViewQueries()
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            Contact cs = new Contact();
            ViewBag.tbl = cs.View_Enquiry();
            return View();
        }
        public ActionResult ViewDestination()
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            View_Destination vd;
            List<View_Destination> lst = new List<View_Destination>();
            string cmd = "select * from destination order by id desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    vd = new View_Destination();
                    vd.id = Convert.ToString(dt.Rows[i]["id"]);
                    vd.Destination_Name = Convert.ToString(dt.Rows[i]["dname"]);
                    vd.description = Convert.ToString(dt.Rows[i]["description"]);
                    vd.price = Convert.ToString(dt.Rows[i]["dprice"]);
                    vd.duration = Convert.ToString(dt.Rows[i]["dduration"]);
                    vd.image = Convert.ToString(dt.Rows[i]["pic"]);
                    vd.date= Convert.ToString(dt.Rows[i]["date"]);
                    lst.Add(vd);
                }
            }
            else
            {
                ViewBag.msg = "No REcords found";
            }
            return View(lst);
        }
        public ActionResult ViewVendors()
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            Vendor v;
            List<Vendor> lst = new List<Vendor>();
            string cmd = "select * from vendors order by vid desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    v = new Vendor();
                    ViewBag.id = Convert.ToString(dt.Rows[i]["vid"]);
                    v.Vendor_Name = Convert.ToString(dt.Rows[i]["vname"]);
                    v.Vendor_Email = Convert.ToString(dt.Rows[i]["vemail"]);
                    v.Vendor_Mobile = Convert.ToString(dt.Rows[i]["vmobile"]);
                    v.Vendor_Location = Convert.ToString(dt.Rows[i]["vlocation"]);
                    v.Vendor_adhar = Convert.ToString(dt.Rows[i]["vadhar"]);
                    ViewBag.date = Convert.ToString(dt.Rows[i]["vdate"]);
                    ViewBag.status = Convert.ToString(dt.Rows[i]["status"]);
                    lst.Add(v);
                }
            }
            else
            {
                ViewBag.msg = "No Vendors Exists";
            }
            return View(lst);
        }
        public ActionResult UpdateVendorDetails(string up)
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            Vendor v = null;
            string qry = "select * from vendors where vemail='" + up + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    v = new Vendor();
                    v.Vendor_Name = Convert.ToString(dt.Rows[i]["vname"]);
                    v.Vendor_Email = Convert.ToString(dt.Rows[i]["vemail"]);
                    v.Vendor_Mobile = Convert.ToString(dt.Rows[i]["vmobile"]);
                    v.Vendor_Location = Convert.ToString(dt.Rows[i]["vlocation"]);
                    v.Vendor_adhar = Convert.ToString(dt.Rows[i]["vadhar"]);
                }

            }
            return View(v);
        }
        [HttpPost]
        public ActionResult UpdateVendorDetails(Vendor v) 
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string qry = "update vendors set vname='" + v.Vendor_Name + "', vmobile='" + v.Vendor_Mobile + "', vlocation='" + v.Vendor_Location + "', vadhar='" + v.Vendor_adhar + "' where vemail='" + v.Vendor_Email + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
                ViewBag.msg = "Detail updated successfully";
            else
                ViewBag.msg = "Unable to update";
            return View();
        }
        public ActionResult ViewUsers()
        {
            if (Session["mid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            List<User> lst = new List<User>();
            User u;
            string cmd = "select * from users order by uid desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    u = new User();
                    ViewBag.id = Convert.ToString(dt.Rows[i]["uid"]);
                    u.Name = Convert.ToString(dt.Rows[i]["uname"]);
                    u.Email = Convert.ToString(dt.Rows[i]["uemail"]);
                    u.Phone = Convert.ToString(dt.Rows[i]["umobile"]);
                    u.Gender = Convert.ToString(dt.Rows[i]["gender"]);
                    u.Address = Convert.ToString(dt.Rows[i]["uaddress"]);
                    u.State = Convert.ToString(dt.Rows[i]["state"]);
                    u.District = Convert.ToString(dt.Rows[i]["district"]);
                    u.City = Convert.ToString(dt.Rows[i]["city"]);
                    ViewBag.date = Convert.ToString(dt.Rows[i]["udate"]);
                    lst.Add(u);
                  
                }
            }
            return View(lst);
        }

    }
}