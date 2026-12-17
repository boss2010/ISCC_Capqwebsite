using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModels
{
    using System.ComponentModel.DataAnnotations;

    public class FeesAltahsilVM
    {
        [Required(ErrorMessage = "\u0627\u0644\u0645\u0643\u062A\u0628 \u0645\u0637\u0644\u0648\u0628")]
        public string? office { get; set; }

        public List<string> Offices { get; set; } = new();

        [StringLength(250, ErrorMessage = "القسم لا يتجاوز 250 حرف")]
        public string? Department { get; set; }

        [StringLength(250, ErrorMessage = "الصنف لا يتجاوز 250 حرف")]
        public string? Item { get; set; }

        public string? Customs_Certificate_Number { get; set; }

        [Required(ErrorMessage = "الرقم القومي مطلوب")]
        [RegularExpression(@"^\d{14}$",
            ErrorMessage =
            "الرقم القومي يجب أن يكون 14 رقم")]
        public string National_ID { get; set; }

        public string? Tax_Registry { get; set; }

        public string? Commercial_Register { get; set; }

        [StringLength(
            100,
            ErrorMessage = "رقم السجل (الدفتر) لا يتجاوز 100 حرف")]
        public string? Ledger_Number { get; set; }

        [Required(ErrorMessage = "اسم الشركة مطلوب")]
        public string? Name { get; set; }
        public decimal Amount_Total { get; set; }
        public string? FarmName { get; set; }

        public int? EntityType { get; set; }

        public long? EntityId { get; set; }

        public long? DelegateId { get; set; }

        public List<DelegateVM> Delegates { get; set; } = new();

        public List<FeeVM> Fees { get; set; } = new();
    }

    public class DelegateVM
    {
        public long ID { get; set; }

        public string Name { get; set; } = null!;

        public string NationalID { get; set; } = null!;
    }

    public class FeeVM
    {
        public byte FeesType_ID { get; set; }

        public string FeesName { get; set; }

        public bool Selected { get; set; }

        public bool IsFixedPrice { get; set; }

        [StringLength(
            250,
            ErrorMessage = "بيان فرق الرسوم لا يتجاوز 250 حرف")]
        public string? FeeDescription { get; set; }

        [Range(
            0,
            999999,
            ErrorMessage = "العدد يجب أن يكون صفرًا أو أكبر")]
        public int Quantity { get; set; }

        [Range(
            0.01,
            999999999,
            ErrorMessage =
            "قيمة الرسوم يجب أن تكون أكبر من صفر")]
        public decimal? Amount { get; set; }
    }
}
