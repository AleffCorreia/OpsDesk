using OpsDesk.Domain.Enums;
using System.ComponentModel.DataAnnotations;


namespace OpsDesk.Application.Features.Tickets.DTOs
{
    public class CreateTicketRequest
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(2000, ErrorMessage = "A descrição deve ter no máximo 2.000 caracteres.")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 4, ErrorMessage = "Selecione uma prioridade válida.")]
        public TicketPriority Priority { get; set; }

    }
}
