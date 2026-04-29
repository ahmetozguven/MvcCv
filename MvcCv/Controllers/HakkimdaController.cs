using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{
    public class HakkimdaController : Controller
    {
        // GET: Hakkimda
        GenericRepository<TblHakkimda> repo = new GenericRepository<TblHakkimda>();
        [HttpGet]
        public ActionResult Index()
        {
            var hakkimda = repo.List();
            return View(hakkimda);
        }
        [HttpPost]
        public ActionResult Index(TblHakkimda p)
        {
            var t = repo.Find(x => x.ID == 1);
            t.Aciklama = p.Aciklama;
            t.Adres=p.Adres;
            t.Ad=p.Ad;
            t.Soyad=p.Soyad;
            t.Telefon=p.Telefon;
            t.Resim =p.Resim;
            t.Mail=p.Mail;
            repo.TUpdate(t);
            return RedirectToAction("Index");
        }
    }
}