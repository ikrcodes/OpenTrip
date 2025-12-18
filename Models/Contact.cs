using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class Contact
    {
        [Required(ErrorMessage ="Name is required")]
        [Display(Name="Enter Your Name")]
        [MinLength(3,ErrorMessage ="Name should be atleast 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Message is required")]
        [Display(Name = "Write Message..")]
        public string Msg { get; set; }

        //code for add enquiry
        public string Add_Enquiry(string userid)
        {
            string msg = "";
            string qry = "insert into contact(userid,name,msg,date) values('"+userid+"','"+Name+"','"+Msg+"','"+DateTime.Now.ToString()+"')";
            if (DatabaseManager.Insert_Update_Delete(qry))
                msg = "Enquiry Sent Successfully!";
            else
                msg = "Enquiry Failed!";
            return msg;
        }
        public string View_Enquiry()
        {
            string tbl = "";
            string qry = "select * from contact order by id desc";
            DataTable dt = DatabaseManager.DisplayAllRecords(qry);
            if (dt.Rows.Count > 0)
            {
                tbl += "<table class='table table-responsive'>";
                tbl += "<tr style='color:white; background:var(--bg-nav)'><th>S.No.</th><th>User Name</th><th>User Id</th><th>User Message</th><th>Date</th><th>Reply</th></tr>";
                for(int i=0; i<dt.Rows.Count; i++)
                {
                    tbl += "<tr>";
                    tbl += "<td>" + dt.Rows[i]["id"] +"</td>";
                    tbl += "<td>" + dt.Rows[i]["name"] + "</td>";
                    tbl += "<td>" + dt.Rows[i]["userid"] + "</td>";
                    tbl += "<td>" + dt.Rows[i]["msg"] + "</td>";
                    tbl += "<td>" + dt.Rows[i]["date"] + "</td>";
                    tbl += "<td><a class='nav-link text-info' href='/Admin/QueryResponse?id="+ dt.Rows[i]["id"]+ "'>Reply <span class='fa fa-mail-forward'></span></a></td>";
                    tbl += "</tr>";
                }
                tbl += "</table>";
            }
            return tbl;
        }
    }
}