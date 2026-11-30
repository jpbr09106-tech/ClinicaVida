namespace ClinicaVida.Web.Models;

public static class ClinicaEmMemoria
{
    public static List<Especialidade> Especialidades { get; } = new()
    {
        new() { Id = 1, Nome = "Cardiologia", Descricao = "Coração e vasos" },
        new() { Id = 2, Nome = "Dermatologia", Descricao = "Pele, cabelos e unhas" },
        new() { Id = 3, Nome = "Neurologia", Descricao = "Cérebro, nervos e medula" },
        new() { Id = 4, Nome = "Pediatria", Descricao = "Crianças e adolescentes" }
    };

    public static List<Medico> Medicos { get; } = new()
    {
        new() { Id = 1, Nome = "Dra. Ana Beatriz", Crm = "12345-SP", EspecialidadeId = 1 },
        new() { Id = 2, Nome = "Dr. Bruno Costa", Crm = "23456-SP", EspecialidadeId = 2 },
        new() { Id = 3, Nome = "Dr. Carlos Eduardo", Crm = "34567-SP", EspecialidadeId = 1 },
        new() { Id = 4, Nome = "Dra. Fernanda Lima", Crm = "45678-SP", EspecialidadeId = 3 },
        new() { Id = 5, Nome = "Dr. João Pedro", Crm = "56789-SP", EspecialidadeId = 4 },
        new() { Id = 6, Nome = "Dra. Mariana Souza", Crm = "67890-SP", EspecialidadeId = 2 }
    };
}
