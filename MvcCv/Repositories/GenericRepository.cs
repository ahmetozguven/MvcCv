using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using MvcCv.Models.Entity;

namespace MvcCv.Repositories
{
    public class GenericRepository<T> where T : class,new()
    {
        DbCvEntities db = new DbCvEntities();
        public List<T> List()
        {
            return db.Set<T>().ToList();    
        }
        public void TAdd(T p)
        {
            db.Set<T>().Add(p);
            db.SaveChanges();
        }
        public void TDelete(T p) 
        { 
            db.Set<T>().Remove(p);
            db.SaveChanges();
        }
        public T TGet(int id) 
        {
            return db.Set<T>().Find(id);      
        }
        public void TUpdate(T p) 
        {
            try
            {
                db.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                // Doğrulama hatalarının ayrıntılarını almak için:
                var hataMesajlari = ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(e => $"Alan: {e.PropertyName} - Hata: {e.ErrorMessage}")
                    .ToList();

                // Tüm hataları tek bir metinde birleştir
                var tumHatalar = string.Join(Environment.NewLine, hataMesajlari);

                // Hataları görünür hale getir (geliştirme ortamında)
                throw new Exception("Entity doğrulama hataları:\n" + tumHatalar, ex);
            }
            catch (Exception ex)
            {
                // Diğer genel hatalar için
                throw new Exception("TUpdate metodunda beklenmeyen bir hata oluştu: " + ex.Message, ex);
            }

        }
        public T Find(Expression<Func<T,bool>> where) 
        { 
            return db.Set<T>().FirstOrDefault(where);
        }

    }
}