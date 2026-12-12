using System.ComponentModel.DataAnnotations;

namespace Model.MasterAppSettings
{
    public class GetListRequestModel : AddUpdateRequestModel
    {
        [Required]
        public int PageNo { get; set; }

        [Required]

        public int PageSize { get; set; } = 30;
        public string? SearchKeyword { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
