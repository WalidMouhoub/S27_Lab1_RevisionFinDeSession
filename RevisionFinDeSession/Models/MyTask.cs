using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "NameRequired")]
        [Display(Name = "Name")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "NameStringLength")]
        public string Name { get; set; }

        [Required(ErrorMessage = "CommentRequired")]
        [Display(Name = "Comments")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "CommentStringLength")]
        public string Comments { get; set; }

        public DateTime? CompletionDate { get; set; }

        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [ValidateNever]
        public Project Project { get; set; }
    }
}
