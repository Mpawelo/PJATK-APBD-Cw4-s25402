using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PcManager.Models;

public class PCComponent
{
    public int PCId { get; set; }
    public PC PC { get; set; } = null!;

    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; } = string.Empty;
    public Component Component { get; set; } = null!;

    public int Amount { get; set; }
}