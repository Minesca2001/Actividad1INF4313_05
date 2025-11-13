using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Actividad3LengProg3.Models
{
    public class EstudianteViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La matrícula es obligatoria")]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "El máximo de caracteres para la matrícula es 15 y el minimo 6 caracteres")]
        [Display(Name = "Matricula")]
        public string Matricula { get; set; }

        [Required(ErrorMessage = "La carrera es obligatoria y debe ser seleccionada")]
        [Display(Name = "Carrera")]
        public string Carrera { get; set; }

        [Required(ErrorMessage = "El recinto es obligatorio y debe ser seleccionado")]
        [Display(Name = "Recinto")]
        public string Recinto { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio y debe ser seleccionado")]
        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [Display(Name = "Correo")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "El celular es obligatorio y debe ser introducido")]
        [MinLength(10)]
        [Display(Name = "Celular")]
        public string Celular { get; set; }

        [Phone(ErrorMessage = "El teléfono es obligatorio y debe ser introducido")]
        [MinLength(10)]
        [Display(Name = "Telefono")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La direccion es obligatoria")]
        [StringLength(200, ErrorMessage = "El máximo de caracteres para la direccion es 200 caracteres")]
        [Display(Name = "Direccion")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria y debe ser introducida")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public string Fecha_de_Nacimiento { get; set; }

        [Required(ErrorMessage = "El genero es obligatorio y debe ser seleccionado")]
        [Display(Name = "Genero")]
        public string Genero { get; set; }

        [Required(ErrorMessage = "El turno es obligatorio y debe ser seleccionado")]
        [Display(Name = "Turno")]
        public string Turno { get; set; }

        [Display(Name = "¿Estás Becado?")]
        public bool Beca { get; set; } = true;
    }
}