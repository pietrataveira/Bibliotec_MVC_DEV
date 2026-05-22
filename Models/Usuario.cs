using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;

namespace Bibliotec_MVC_DEV.Models
{
    public class Usuario
    {
        [Key]

        public int id { get; set; }

        [Required]
        [StringLength(20)]

        public string Matricula { get; set; } = null!;

        public bool Ativo {get; set; }

        [Required]
        [StringLength(100)]

        public string Nome {get; set; } = null!;

        [Required]
        [StringLength(100)]

          public string E-mail {get; set; } = null!;

        [Required]
        [StringLength(100)]

          public string Senha {get; set; } = null!;

        [Required]
        [StringLength(100)]

          public string Numcel {get; set; } = null!;

          public bool TipoBib {get; set;}

          public ICollection<Reserva> Reservas MyProperty {get; set; } = new List<Reserva>();
          


    }
}