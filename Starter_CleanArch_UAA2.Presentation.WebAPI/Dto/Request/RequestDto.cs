using System.ComponentModel.DataAnnotations;

namespace Starter_CleanArch_UAA2.Presentation.WebAPI.Dto.Request
{
    public class RequestDto
    {

        [MaxLength(320)]
        public required string Mail { get; set; }

        
        public required bool NewsAccept { get; set; }

        public required bool RecapAccept { get; set; }

        public required bool DayNewsAccept { get; set; }

    }
}
