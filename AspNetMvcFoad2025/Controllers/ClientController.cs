using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;
using AspNetMvcFoad2025.Models;


namespace AspNetMvcFoad2025.Controllers
{
    public class ClientController : Controller
    {
        BdTrackingContext db = new BdTrackingContext();
        // GET: Client
        public ActionResult Index()
        {
            return View(db.clients.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        //public ActionResult Details(int id)
        //{
        //    Client client = db.clients.Find(id);
        //    if (client == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(client);
        //}
    }
}