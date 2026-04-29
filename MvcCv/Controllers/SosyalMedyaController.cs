using MvcCv.Models.Entity;
using MvcCv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcCv.Controllers
{
    public class SosyalMedyaController : Controller
    {
        // GET: SosyalMedya
        GenericRepository<TblSosyalMedya> repo=new GenericRepository<TblSosyalMedya> ();
        public ActionResult Index()
        {
            var sosyalmedya = repo.List();
            return View(sosyalmedya);
        }
        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Ekle(TblSosyalMedya p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult SayfaGetir(int id)
        {
            var sosyal=repo.Find(x=>x.ID==id);
            return View(sosyal);
        }
        [HttpPost]
        public ActionResult SayfaGetir(TblSosyalMedya p)
        {
            var t = repo.Find(x => x.ID == p.ID);
            t.Ad=p.Ad;  
            t.Link=p.Link;
            t.icon=p.icon;
            t.Durum = true;
            repo.TUpdate(t);
            return RedirectToAction("Index");
        }
        public ActionResult Sil(int id)
        {
            var hesap=repo.Find(x=>x.ID==id);
            hesap.Durum = false;
            repo.TUpdate(hesap);
            return RedirectToAction("Index");   
        }
    }
}