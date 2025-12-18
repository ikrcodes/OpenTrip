using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Tour_Travels.Models;

namespace Tour_Travels.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult Tours()
        {
            return View();
        }
        public ActionResult TourDetails(int id)
        {
            View_Destination vd = new View_Destination();
            string qry = "select * from Destination where id='" + id + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                vd.id = Convert.ToString(dt.Rows[0]["id"]);
                vd.Destination_Name = Convert.ToString(dt.Rows[0]["dname"]);
                vd.image = Convert.ToString(dt.Rows[0]["pic"]);
                vd.price = Convert.ToString(dt.Rows[0]["dprice"]);
                vd.description = Convert.ToString(dt.Rows[0]["description"]);
                vd.duration = Convert.ToString(dt.Rows[0]["dduration"]);
                vd.Destination_Location = Convert.ToString(dt.Rows[0]["location"]);
                vd.Destination_State = Convert.ToString(dt.Rows[0]["state"]);
                vd.date = Convert.ToString(dt.Rows[0]["date"]);
            }
            return View(vd);

        }
        public ActionResult Gallery()
        {
            return View();
        }
        public ActionResult Contact()
        {



            ViewBag.userid = Session["uid"];
            return View();
        }
        [HttpPost]
        public ActionResult Contact(Contact cs, string userid)
        {
            if (Session["uid"] == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                ViewBag.msg = cs.Add_Enquiry(userid);
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult Register()
        {
            User u = new User();
            u.Email = "";
            return View(u);
        }
        [HttpPost]
        public ActionResult Register(User u)
        {
            if (ModelState.IsValid)
            {
                ViewBag.msg = u.Register();
                ModelState.Clear();
                return RedirectToAction("Login", "Home");
            }
            return View();
        }
        public ActionResult Login()
        {
            CaptchaManager cg = new CaptchaManager();
            ViewBag.cph = cg.CaptchaCode();
            return View();
        }

        [HttpPost]
        public ActionResult Login(Login lg, string txtcaptcha, string txtcaptchacode)
        {
            // Naya captcha har request ke liye (page pe dubara dikhane ke liye)
            CaptchaManager cg = new CaptchaManager();
            ViewBag.cph = cg.CaptchaCode();

            if (txtcaptcha != txtcaptchacode)
            {
                ViewBag.msg = "Captcha code not matched";
                return View();
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            string cmd = "select * from login where email='" + lg.UserId + "' and password='" + lg.Password + "' and status='yes'";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);

            if (dt.Rows.Count == 0)
            {
                ViewBag.msg = "No record found here";
                return View();
            }

            string type = Convert.ToString(dt.Rows[0]["type"]);

            if (type == "vendor")
            {
                Session["vid"] = lg.UserId;
                return RedirectToAction("Dashboard", "Vendor");
            }
            else if (type == "user")
            {
                Session["uid"] = lg.UserId;
                return RedirectToAction("Profile", "User");
            }
            else if (type == "manager")
            {
                Session["mid"] = lg.UserId;
                return RedirectToAction("Dashboard", "Manager");
            }
            else if (type == "admin")
            {
                Session["aid"] = lg.UserId;
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                ViewBag.msg = "No valid type here";
                return View();
            }
        }
        public JsonResult RefreshCaptcha()
        {
            CaptchaManager cm = new CaptchaManager();
            string msg = cm.CaptchaCode();
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DropDown()
        {
            return View();
        }
        public JsonResult DropDownState(string Country)
        {
            string ddl = "";
            string cmd = " select * from state where cid ='" + Country + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ddl += "<option value='" + dt.Rows[i]["sid"] + "'>" + dt.Rows[i]["sname"] + "</option>";
                }
            }
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DropDownCity(string State)
        {
            string ddl = "";
            string cmd = " select * from city where sid ='" + State + "'";
            DataTable dt = DatabaseManager.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ddl += "<option value='" + dt.Rows[i]["ctid"] + "'>" + dt.Rows[i]["ctname"] + "</option>";
                }
            }
            return Json(ddl, JsonRequestBehavior.AllowGet);
        }

        private readonly string baseUrl = "https://countriesnow.space/api/v0.1";

        public ActionResult DropDownApi()
        {
            return View();
        }
        //get countries

        public JsonResult GetCountries()
        {
            List<string> countries = new List<string>();
            using (var client = new HttpClient())
            {
                var response = client.GetAsync(baseUrl + "/countries/positions").Result;
                var jsonString = response.Content.ReadAsStringAsync().Result;
                var json = JObject.Parse(jsonString);
                var data = json["data"];
                foreach (var item in data)
                {
                    countries.Add(item["name"].ToString());
                }
            }
            return Json(countries, JsonRequestBehavior.AllowGet);
        }
        //get states by country
        [HttpPost]
        public JsonResult GetStates(string country)
        {
            List<string> states = new List<string>();

            using (var client = new HttpClient())
            {
                // JSON body: { "country": "India" }
                string body = "{\"country\":\"" + country + "\"}";
                var content = new StringContent(body, Encoding.UTF8, "application/json");

                var response = client.PostAsync(baseUrl + "/countries/states", content).Result;
                var jsonString = response.Content.ReadAsStringAsync().Result;

                var json = JObject.Parse(jsonString);
                var statesArray = json["data"]["states"];

                foreach (var item in statesArray)
                {
                    states.Add(item["name"].ToString());
                }
            }

            return Json(states, JsonRequestBehavior.AllowGet);
        }

        // 3) Get cities by country + state
        [HttpPost]
        public JsonResult GetCities(string country, string state)
        {
            List<string> cities = new List<string>();

            using (var client = new HttpClient())
            {
                // JSON body: { "country": "India", "state": "Uttar Pradesh" }
                string body = "{\"country\":\"" + country + "\",\"state\":\"" + state + "\"}";
                var content = new StringContent(body, Encoding.UTF8, "application/json");

                var response = client.PostAsync(baseUrl + "/countries/state/cities", content).Result;
                var jsonString = response.Content.ReadAsStringAsync().Result;

                var json = JObject.Parse(jsonString);
                var citiesArray = json["data"]; // array of strings

                foreach (var item in citiesArray)
                {
                    cities.Add(item.ToString());
                }
            }

            return Json(cities, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult ChangePhoto(HttpPostedFileBase pic)
        {
            string userid = Convert.ToString(Session["uid"]);
            if (userid == null || userid == "")
            {
                return RedirectToAction("Login", "Home");
            }
            File_Upload_Compress fuc = new File_Upload_Compress();
            string path = Server.MapPath("~/Content/ProfilePhoto/" + (pic.FileName));
            byte[] image = new byte[pic.ContentLength];
            pic.InputStream.Read(image, 0, image.Length);
            File_Upload_Compress.CompressImage(path, "", image);

            string qry = "update Users set pic='" + pic.FileName + "' where uemail='" + userid + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
            {
                Response.Write("<script>alert('Profile Photo Updated Successfully')</script>");
                return RedirectToAction("Profile","User");
            }
            else
            {
                Response.Write("<script>alert('Error Occurred, Try Again');window.location='/User/Profile';</script>");
            }
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.RemoveAll();
            return RedirectToAction("Index", "Home");
        }
    }
    
}