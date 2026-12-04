using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace TechService.data.models
{
    public class RepairOrder
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [ForeignKey(nameof(DeviceId))]
        [Required]
        public int DeviceId { get; set; }

        [MaxLength(300)]
        [Required]
        public string ReportedProblem { get; set; }
        
        [Required]
        public DateTime CreatedOn { get; set; }
        public bool IsCompleted { get; set; }

        public ICollection<RepairTask>  RepairTasks{ get; set; } = new List<RepairTask>();

        public Device Device { get; set; }
    }
}
