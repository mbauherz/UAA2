using Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Repositories;
using Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Services;
using Starter_CleanArch_UAA2.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Starter_CleanArch_UAA2.ApplicationCore.Services
{
    public class InscriptionService : IInscriptionService

    {
        private IInscriptionRepository _inscriptionRepository;
        public InscriptionService(IInscriptionRepository inscriptionRepository)
        {
            _inscriptionRepository = inscriptionRepository;
        }

        public Inscription Abonner(Inscription inscription)
        {
            if (string.IsNullOrEmpty(inscription.Mail))
            {
                throw new ArgumentNullException("votre adresse mail n'est pas valide");
            }

            Inscription i = _inscriptionRepository.Insert(inscription);

            //envoyer mail

            return i;

        }



        public void SeDesabonner(string mail)
        {

            bool success = _inscriptionRepository.Delete(mail);
            if (!success)

            {
                throw new Exception($"Le désabonnement de l'adresse mail {mail} n'a pu être réalisé avec succès");
            }

        }


        public Inscription? GetByMail(string mail)

        {
            if (mail is not null)
            {
                Inscription? result = _inscriptionRepository.GetByMail(mail);

                return result;
            }

            throw new ArgumentNullException();
        }
    }

      
}
