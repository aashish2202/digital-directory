using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DigitalDirectory.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Modify this template to jump-start your ASP.NET MVC application.";

            return View();
        }

        public virtual JsonResult District()
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.DistrictDataTableAdapter table = new DAL.MemberDetailsTableAdapters.DistrictDataTableAdapter();
            DigitalDirectory.DAL.MemberDetails dataset = new DAL.MemberDetails();
            var data=table.GetDataDistrict();
            IEnumerable<SelectListItem> ilist;
            ilist = (from name in data.AsEnumerable()
                    select new SelectListItem()
                    {
                        Text = name.District
                    }).ToList<SelectListItem>().GroupBy(x=>x.Text).Select(y=>y.FirstOrDefault());
            return Json(ilist);
        }

        public virtual JsonResult Loksabha(string value)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.LoksabhaDataTableAdapter table = new DAL.MemberDetailsTableAdapters.LoksabhaDataTableAdapter();
            var data = table.GetDataLoksabha(value);
            IEnumerable<SelectListItem> ilist;
            ilist = (from name in data.AsEnumerable()
                     select new SelectListItem()
                     {
                         Text = name.Loksabha
                     }).ToList<SelectListItem>().GroupBy(x => x.Text).Select(y => y.FirstOrDefault());
            return Json(ilist);
        }
        public virtual JsonResult Vidhansabha(string value)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.VidhansabhaDataTableAdapter table = new DAL.MemberDetailsTableAdapters.VidhansabhaDataTableAdapter();
            var data = table.GetDataVidhansabha(value);
            IEnumerable<SelectListItem> ilist;
            ilist = (from name in data.AsEnumerable()
                     select new SelectListItem()
                     {
                         Text = name.Vidhansabha
                     }).ToList<SelectListItem>().GroupBy(x => x.Text).Select(y => y.FirstOrDefault());
            return Json(ilist);
        }
        public virtual JsonResult Mandal(string value)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.MandalDataTableAdapter table = new DAL.MemberDetailsTableAdapters.MandalDataTableAdapter();
            var data = table.GetDataVidhansabha(value);
            IEnumerable<SelectListItem> ilist;
            ilist = (from name in data.AsEnumerable()
                     select new SelectListItem()
                     {
                         Text = name.Mandal
                     }).ToList<SelectListItem>().GroupBy(x => x.Text).Select(y => y.FirstOrDefault());
            return Json(ilist);
        }
        public virtual JsonResult SearchByDistrict(string value)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter table = new DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter();
            var data = table.GetDataByDistrict(value);
            IEnumerable<DigitalDirectory.Models.ITTeamDetail> ilist = CreateDetailList(data);
            return Json(ilist);
        }
        public virtual JsonResult SearchByLoksabha(string value, string value1)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter table = new DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter();
            var data = table.GetDataByLoksabha(value,value1);
            IEnumerable<DigitalDirectory.Models.ITTeamDetail> ilist = CreateDetailList(data);
            return Json(ilist);
        }
        public virtual JsonResult SearchByVidhansabha(string value, string value1, string value2)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter table = new DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter();
            var data = table.GetDataByVidhansabha(value,value1,value2);
            IEnumerable<DigitalDirectory.Models.ITTeamDetail> ilist = CreateDetailList(data);
            return Json(ilist);
        }
        public virtual JsonResult SearchByMandal(string value, string value1, string value2,string value3)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter table = new DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter();
            var data = table.GetDataByMandal(value, value1, value2,value3);
            IEnumerable<DigitalDirectory.Models.ITTeamDetail> ilist = CreateDetailList(data);
            return Json(ilist);
        }

        public virtual JsonResult SearchByName(string value)
        {
            DigitalDirectory.DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter table = new DAL.MemberDetailsTableAdapters.ITTeamDetailTableAdapter();
            value = string.Format("%{0}%", value);
            var data = table.GetDataByName(value);
            IEnumerable<DigitalDirectory.Models.ITTeamDetail> ilist = CreateDetailList(data);
            return Json(ilist);
        }

        private static IEnumerable<Models.ITTeamDetail> CreateDetailList(DAL.MemberDetails.ITTeamDetailDataTable data)
        {
            IEnumerable<DigitalDirectory.Models.ITTeamDetail> ilist;
            ilist = (from name in data.AsEnumerable()
                     select new DigitalDirectory.Models.ITTeamDetail()
                     {
                         Name = name.Name,
                         Mobile = name.MobileNo,
                         WhatsApp = name.IsWhatsAppNoNull() ? "" : name.WhatsAppNo,
                         Email = name.IsEmailIDNull() ? "" : name.EmailID,
                         Qualification = name.IsQualificationNull() ? "" : name.Qualification,
                         Profession = name.IsProfessionNull() ? "" : name.Profession,
                         Facebook = name.IsFacebookIDNull() ? "" : name.FacebookID,
                         Twitter = name.IsTwitterIDNull() ? "" : name.TwitterID,
                         Responsibility = name.IsResponsibilityNull() ? "" : name.Responsibility,
                         Address = name.Address,
                         Loksabha = name.Loksabha,
                         Vidhansabha = name.Vidhansabha,
                         Mandal = name.Mandal
                     }).ToList<DigitalDirectory.Models.ITTeamDetail>().GroupBy(x => x.Mobile).Select(y => y.FirstOrDefault());
            return ilist;
        }
    }
}
