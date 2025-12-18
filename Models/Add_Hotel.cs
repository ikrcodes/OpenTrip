using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class Add_Hotel
    {
        [Display(Name ="Enter Hotel Name")]
        [Required(ErrorMessage ="please enter hotel name")]
        public string Hotel_Name { get; set; }
        [Display(Name = "Enter Hotel Price")]
        [Required(ErrorMessage = "please enter hotel price")]
        public string Hotel_Price { get; set; }
        [Display(Name = "Enter Hotel Location")]
        [Required(ErrorMessage = "please enter hotel location")]
        public string Hotel_Location { get; set; }
        [Display(Name = "Enter Hotel Address")]
        [Required(ErrorMessage = "please enter hotel address")]
        public string Hotel_Address { get; set; }


        //code for add hotel
        public string Add_Hotel_Details(string vid)
        {
            string msg = "";
            string qry = "insert into hotel(vendorid,hname,hprice,hlocation,haddress,hdate,status) values('"+vid+"','" + Hotel_Name + "','" + Hotel_Price + "','" + Hotel_Location + "','" + Hotel_Address + "','" + DateTime.Now.ToString() + "','1')";
            if (DatabaseManager.Insert_Update_Delete(qry))
                msg = "Hotel Added Successfully!";
            else
                msg = "Failed to add hotel!";
            return msg;
        }

        public string Display_Hotel_Records(string vendorid)
        {
            var tbl = "";
            string qry = "select * from hotel where vendorid='" + vendorid + "' and status='1' order by hid desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                tbl += "<table class='table table-responsive'>";
                tbl += "<tr class='text-white bg-info'><th>S.No.</th><th>Hotel Name</th><th>Hotel Price</th><th>Location</th><th>Address</th><th>Edit</th><th>Add Pictures</th><th>Delete</th></tr>";
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    tbl += "<tr>";
                    tbl += "<td>" + dt.Rows[i]["hid"] +"</td>";
                    tbl += "<td>" + dt.Rows[i]["hname"] + "</td>";
                    tbl += "<td>" + dt.Rows[i]["hprice"] + "</td>";
                    tbl += "<td>" + dt.Rows[i]["hlocation"] + "</td>";
                    tbl += "<td>" + dt.Rows[i]["haddress"] + "</td>";
                    tbl += "<td class='text-success'><a href='/Vendor/UpdateHotel?hid=" + dt.Rows[i]["hid"] + "' class=' nav-link'><span class='fa fa-edit'></span></a></td>";
                    tbl += "<td class='text-info'><a href='/Vendor/Add_Hotel_Picture?hid="+ dt.Rows[i]["hid"] + "' class=' nav-link'><span class='fa fa-image'></span></a></td>";
                    tbl += "<td class='text-danger'><a href='/Vendor/DeleteHotel?hid=" + dt.Rows[i]["hid"] + "' class=' nav-link'><span class='fa fa-trash-o'></span></a></td>";
                    tbl += "</tr>";
                }
                tbl += "</table>";
            }
            return tbl;
        }
        public string Update_Hotel(string id,string vendorid)
        {
            string msg = "";
            string qry = "update hotel set hname='" + Hotel_Name + "',hprice='" + Hotel_Price + "',hlocation='" + Hotel_Location + "', haddress='" + Hotel_Address + "' where hid='" + id + "' and vendorid='" + vendorid + "'";
            if (DatabaseManager.Insert_Update_Delete(qry))
                msg = "Hotel details updated";
            else
                msg = "failed to update hotel details";
            return msg;
        }
    }
}