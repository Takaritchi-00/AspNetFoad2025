using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetMvcFoad2025.Models
{
    public class Client:UsersColis
    {
        [MaxLength(10), Display(Name = "Code Client"), Required(ErrorMessage = "*")]
        public string CodeClient { get; set; }
    }
}