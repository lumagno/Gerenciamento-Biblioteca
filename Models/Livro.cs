using System.Security.Cryptography;

namespace luiz.magnagnagno.models;

public class Livro
{
    public string Nome { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;

    public bool Emprestado { get; set; } = false;

    public DateTime CriadoEm { get; set; } = DateTime.Now;
}