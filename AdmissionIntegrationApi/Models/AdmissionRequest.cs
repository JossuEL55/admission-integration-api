using System.ComponentModel.DataAnnotations;

namespace AdmissionIntegrationApi.Models
{
    //Modelo para la solicitud de admisión con validaciones de datos utilizando Data Annotations
    public class AdmissionRequest
    {
        [Required(ErrorMessage = "El nombre del estudiante es obligatorio.")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del representante es obligatorio.")]
        public string RepresentativeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "El grado solicitado es obligatorio.")]
        public string Grade { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}