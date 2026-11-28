namespace ClinicaVida.Web.Models;

public static class ClinicaEmMemoria
{
    public static List<Especialidade> Especialidades { get; } = new()
    {
        new() { Id = 1, Nome = "Cardiologia" },
        new() { Id = 2, Nome = "Dermatologia" },
        new() { Id = 3, Nome = "Neurologia" },
        new() { Id = 4, Nome = "Pediatria" }
    };

    public static List<Medico> Medicos { get; } = new()
    {
        new() { Id = 1, Nome = "Ana Beatriz", CRM = "12345-SP", EspecialidadeId = 1 },
        new() { Id = 2, Nome = "Bruno Costa", CRM = "23456-SP", EspecialidadeId = 2 },
        new() { Id = 3, Nome = "Carlos Eduardo", CRM = "34567-SP", EspecialidadeId = 1 },
        new() { Id = 4, Nome = "Fernanda Lima", CRM = "45678-SP", EspecialidadeId = 3 },
        new() { Id = 5, Nome = "João Pedro", CRM = "56789-SP", EspecialidadeId = 4 },
        new() { Id = 6, Nome = "Mariana Souza", CRM = "67890-SP", EspecialidadeId = 2 }
    };
}
