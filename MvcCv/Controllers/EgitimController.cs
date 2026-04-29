using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{        [Authorize]

    public class EgitimController : Controller
    {
        // GET: Egitim
        EgitimRepository repo = new EgitimRepository();
        public ActionResult Index()
        {
            var egitim = repo.List();
            return View(egitim);
        }
        [HttpGet]
        public ActionResult EgitimEkle()
        { return View(); }
        [HttpPost]
        public ActionResult EgitimEkle(TblEgitimlerim p)
        {
            if(!ModelState.IsValid) 
            { 
                return View("EgitimEkle");
            }
            repo.TAdd(p);
            return RedirectToAction("Index");
            
        }
        public ActionResult EgitimSil(int id)
        {   var egitim=repo.Find(x=>x.ID==id);
            repo.TDelete(egitim);
            return RedirectToAction("Index"); 
        }
        [HttpGet]
        public ActionResult EgitimDuzenle(int id)
        {
            var egitim=repo.Find(x=>x.ID==id);
            return View(egitim);
        }
        [HttpPost]
        public ActionResult EgitimDuzenle(TblEgitimlerim p)
        {
            var t=repo.Find(x=> x.ID==p.ID);
            t.Baslik=p.Baslik;
            t.AltBaslik1 = p.AltBaslik1;
            t.AltBaslik2 = p.AltBaslik2;
            t.Tarih=p.Tarih;
            repo.TUpdate(t);
            return RedirectToAction("Index");
        }


    }
}