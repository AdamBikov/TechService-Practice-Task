using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TechService.data.models
{
    public class Customer
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Phone { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
