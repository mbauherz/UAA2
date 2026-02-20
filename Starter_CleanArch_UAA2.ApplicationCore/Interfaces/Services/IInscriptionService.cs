using Starter_CleanArch_UAA2.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Services
{
    public interface IInscriptionService
    {
        Inscription Abonner(Inscription inscription);
        Inscription? GetByMail(string mail);
        void SeDesabonner(string mail);


    }
}
