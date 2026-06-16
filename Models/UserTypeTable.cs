using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace PosSystem.Models
{
    public class UserTypeTable
    {
        [Key]
        public int UserTypeID { get; set; }
        public string UserType { get; set; }
    }
}
