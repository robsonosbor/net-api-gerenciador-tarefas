using System;

namespace GerenciadorTarefas.Models
{
public class Tarefa
{
    public int Id { get; set; }
    public required string Titulo { get; set; }   // garante valor obrigatório
    public required string Descricao { get; set; } // idem
    public DateTime Data { get; set; }
    public StatusTarefa Status { get; set; }
}
}