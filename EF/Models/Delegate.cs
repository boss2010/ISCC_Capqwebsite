using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF.Models;

/// <summary>
/// مندوبون مسجلون للجهات (شركة / فرد / هيئة)
/// EntityTypeID: 6 = شركة، 7 = فرد، 8 = هيئة
/// </summary>
[Table("Delegates")]
public partial class Delegate
{
    [Key]
    public long ID { get; set; }

    public int EntityTypeID { get; set; }

    public long EntityID { get; set; }

    public string DelegateName { get; set; } = null!;

    public string NationalID { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime User_Creation_Date { get; set; }

    public DateTime? User_Updation_Date { get; set; }

    public DateTime? User_Deletion_Date { get; set; }

    public string? AttachmentPath { get; set; }

    public string? AttachmentFileName { get; set; }
}
