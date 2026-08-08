using System.ComponentModel.DataAnnotations;

namespace CasoPractico1.Abstracciones.ModelosParaUI.Cuenta
{
    public class IniciarSesionDto
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
        [Display(Name = "Correo")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; }

        [Display(Name = "Recordarme")]
        public bool Recuerdame { get; set; }

        public string UrlDeRetorno { get; set; }
    }
}
