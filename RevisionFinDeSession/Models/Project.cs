using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }

        [ValidateNever]
        public List<MyTask> MyTasks { get; set; }
    }
}
