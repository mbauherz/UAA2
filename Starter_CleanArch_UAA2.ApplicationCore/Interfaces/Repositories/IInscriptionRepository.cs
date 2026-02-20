using Starter_CleanArch_UAA2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Repositories
{
    public interface IInscriptionRepository
    {
        public Inscription? GetByMail(string courriel);
        public Inscription Insert(Inscription inscription);

        public bool Delete(string mail);

    }
}
