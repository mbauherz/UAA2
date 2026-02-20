
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Starter_CleanArch_UAA2.Domain.Models
{
    public class Inscription
    {
        public long Id { get; set; }


        [EmailAddress(ErrorMessage = "Adresse non Valide")]
        public string Mail { get; set; }

        public bool NewsAccept { get; set; }

         public bool RecapAccept { get;set; }

         public bool DayNewsAccept { get; set; }
       

        public Inscription() { }

        public Inscription(string mail, bool newsAccept, bool recapAccept, bool dayNewsAccept)
        {
            
            Mail = mail;
            NewsAccept = newsAccept;
            RecapAccept = recapAccept;
            DayNewsAccept = dayNewsAccept;
        }
       

    }
}
