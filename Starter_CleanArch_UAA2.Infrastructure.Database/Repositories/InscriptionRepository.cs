using Microsoft.EntityFrameworkCore.ChangeTracking;
using Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Repositories;
using Starter_CleanArch_UAA2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Starter_CleanArch_UAA2.Infrastructure.Database.Repositories
{

    
    public class InscriptionRepository : IInscriptionRepository
    {
        private readonly AppDbContext _DbContext;
        public InscriptionRepository(AppDbContext dbContext)
        {
            _DbContext = dbContext;
        }

       

        public bool Delete(string mail)
        {
            Inscription? target = GetByMail(mail);

            if (target is null)
                {
                return false;
            }
                       
                _DbContext.Remove(target);
                _DbContext.SaveChanges();
                return true;
                                      
        }

        public Inscription? GetByMail(string mail)
        {   


            return _DbContext.Inscriptions.SingleOrDefault(f=>f.Mail == mail);
        }

        public Inscription Insert(Inscription data)
        {



            Inscription elementToAdd = new Inscription(
                data.Mail,
                data.DayNewsAccept,
                data.NewsAccept,
                data.RecapAccept
                );

            EntityEntry<Inscription> element = _DbContext.Inscriptions.Add(elementToAdd);



                _DbContext.SaveChanges();
                //envoyer message

                return element.Entity;
            

        }
                
    }
}
