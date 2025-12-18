using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tour_Travels.Models;

namespace Tour_Travels.Controllers
{
    public class VendorController : Controller
    {
        // GET: Vendor
        public ActionResult Dashboard()
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.session = Session["vid"];
            Session["vlocation"] = null;
            string cmd = "select * from vendors where vemail ='" + Session["vid"] + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
                Session["vlocation"]= dt.Rows[0]["vlocation"];
            ViewBag.location = Session["vlocation"];

            //count values

            //count my destinations
            string cmd1 = "select * from destination where vendorid='" + Session["vid"].ToString() +"'";
            DataTable dt1 = DatabaseManager.DisplayAllRecords(cmd1);
            ViewBag.CountDestinations = dt1.Rows.Count;
            
            //count Hotels
            string cmd2 = "select * from Hotel where vendorid='" + Session["vid"].ToString() +"'";
            DataTable dt2 = DatabaseManager.DisplayAllRecords(cmd2);
            ViewBag.CountHotels = dt2.Rows.Count;
            //count Bookings
            string cmd3 = "select * from Booking where vendorid='" + Session["vid"].ToString() + "'";
            DataTable dt3 = DatabaseManager.DisplayAllRecords(cmd3);
            ViewBag.CountBookings = dt3.Rows.Count;
            //count Complaints
            string cmd4 = "select * from contact";
            DataTable dt4 = DatabaseManager.DisplayAllRecords(cmd4);
            ViewBag.CountQueries = dt4.Rows.Count;
            //count Photos
            string cmd5 = "select * from gallery where vendorid='" + Session["vid"].ToString() + "'";
            DataTable dt5 = DatabaseManager.DisplayAllRecords(cmd5);
            ViewBag.CountPhotos = dt5.Rows.Count;
            return View();
        }
        public ActionResult AddDestination()
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            return View();
        }
        [HttpPost]
        public ActionResult AddDestination(Destinations d)
        {
            if (Session["vid"]==null)
                return RedirectToAction("Login", "Home");
            if (ModelState.IsValid)
            {
                var targetImagePath = Server.MapPath("/Content/Destinations/" + (d.Pic.FileName));
                byte[] image = new byte[d.Pic.ContentLength];
                d.Pic.InputStream.Read(image, 0, image.Length);
                File_Upload_Compress.CompressImage(targetImagePath, "", image);

                var vid = Session["vid"].ToString();
                ViewBag.msg = d.Add_Destination(vid);
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult ViewDestination()
        {
            if(Session["vid"] == null)
                return RedirectToAction("Login", "Home");
            View_Destination vd;
            List<View_Destination> lst = new List<View_Destination>();
            string cmd = "select * from destination where vendorid='" + Session["vid"] + "' order by id desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    vd = new View_Destination();
                    vd.id = dt.Rows[i]["id"].ToString();
                    vd.Destination_Name = dt.Rows[i]["dname"].ToString();
                    vd.description = dt.Rows[i]["description"].ToString();
                    vd.price = dt.Rows[i]["dprice"].ToString();
                    vd.duration = dt.Rows[i]["dduration"].ToString();
                    vd.image = dt.Rows[i]["pic"].ToString();
                    vd.date = dt.Rows[i]["date"].ToString();
                    lst.Add(vd);
                }
                return View(lst);
            }
            return View();
        }
        public ActionResult Profile()
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var id = Session["vid"];
            Vendor vd = null;
            string cmd = "select * from vendors where vemail ='" + id + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                vd = new Vendor();
                vd.Vendor_Name = dt.Rows[0]["vname"].ToString();
                vd.Vendor_Email = dt.Rows[0]["vemail"].ToString();
                vd.Vendor_Mobile = dt.Rows[0]["vmobile"].ToString();
                vd.Vendor_adhar = dt.Rows[0]["vadhar"].ToString();
                vd.Vendor_Location = dt.Rows[0]["vlocation"].ToString(); 
                vd.Vendor_Password = dt.Rows[0]["password"].ToString();
                ViewBag.vid = dt.Rows[0]["vid"].ToString();
                ViewBag.status = dt.Rows[0]["status"].ToString();
                ViewBag.vdate = dt.Rows[0]["vdate"].ToString();
            }
            return View(vd);
        }
        [HttpPost]
        public ActionResult Profile(Vendor v)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string id = Session["vid"] + "";
            ViewBag.show = v.Vendor_MyProfile_Update(id);
            return View();
        }
        public ActionResult Add_Hotel()
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var id = Convert.ToString(Session["vid"]);
            Add_Hotel ah = new Add_Hotel();
            ViewBag.tbl=ah.Display_Hotel_Records(id);
            return View();
        }
        [HttpPost]
        public ActionResult Add_Hotel(Add_Hotel ah)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                Session["hotel"] = ah.Hotel_Name;
                var vid = Session["vid"].ToString();
                ViewBag.tbl = ah.Display_Hotel_Records(vid);
                ViewBag.msg = ah.Add_Hotel_Details(vid);
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult Add_Hotel_Picture(int hid)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.hid = hid;
            return View();
        }
        [HttpPost]
        public ActionResult Add_Hotel_Picture(HttpPostedFileBase pic, int hid)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var targetImagePath = Server.MapPath("/Content/Hotel_Pic/" + (pic.FileName));
            byte[] image = new byte[pic.ContentLength];
            pic.InputStream.Read(image, 0, image.Length);
            File_Upload_Compress.CompressImage(targetImagePath, "", image);

            string cmd = "insert into Hotel_Pic(picture,hid) values('" + pic.FileName + "','" + hid + "')";
            if (DatabaseManager.Insert_Update_Delete(cmd))
                ViewBag.msg = "Picture uploaded!";
            else
                ViewBag.msg = "unable to add";
            return View();
        }
        public ActionResult UpdateHotel(string hid)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            Add_Hotel ah = new Add_Hotel();
            string qry = "select * from hotel where hid='" + hid + "'";
            DataTable dt =DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                ah.Hotel_Name = dt.Rows[0]["hname"].ToString();
                ah.Hotel_Price = dt.Rows[0]["hprice"].ToString();
                ah.Hotel_Location = dt.Rows[0]["hlocation"].ToString();
                ah.Hotel_Address = dt.Rows[0]["haddress"].ToString();
                ViewBag.id = dt.Rows[0]["hid"];
            }
            else
            {
                ViewBag.msg = "No Record Found";
            }
            return View(ah);
        }
        [HttpPost]
        public ActionResult UpdateHotel(string id,Add_Hotel ah)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string qry = "update hotel set hname='" + ah.Hotel_Name + "',hprice='" + ah.Hotel_Price + "',hlocation='" + ah.Hotel_Location + "', haddress='" + ah.Hotel_Address + "' where hid='" + id + "' and vendorid='" + Session["vid"] + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
                return RedirectToAction("Add_Hotel", "Vendor");
            else
                ViewBag.msg = "Failed to delete hotel!";
            return View();

        }
        public ActionResult DeleteHotel(string hid)
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            string qry = "update hotel set status='0' where hid='" + hid + "' and vendorid='" + Session["vid"] + "'";
            if(DatabaseManager.Insert_Update_Delete(qry))
                return RedirectToAction("Add_Hotel", "Vendor");
            else
                ViewBag.msg = "Failed to delete hotel!";
            return View();
        }
        public ActionResult AddGallery()
        {
            //check is login
            if (Session["vid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.vendorid = Session["vid"];
            return View();
        }
        [HttpPost]
        public ActionResult AddGallery(HttpPostedFileBase pic, string vendorid)
        {
            ViewBag.vendorid = Session["vid"];
            if (Session["vid"] == null)
                return RedirectToAction("Login", "Home");
            //code for compress iimage
            var targetPathImage = Server.MapPath("/Content/Gallery/" + (pic.FileName));
            byte[] image = new byte[pic.ContentLength];
            pic.InputStream.Read(image, 0, image.Length);
            File_Upload_Compress.CompressImage(targetPathImage, "", image);

            string qry = "insert into gallery(vendorid,pic,date) values('" + vendorid + "','" + pic.FileName + "','" + DateTime.Now.ToString() + "')";
            if (DatabaseManager.Insert_Update_Delete(qry))
                ViewBag.msg = "Photo uploded successfully";
            else
                ViewBag.msg = "Photo uploading failed";
            return View();
        }
    }
}