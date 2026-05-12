using System.Data;
using luiz.magnagnagno.data;
using luiz.magnagnagno.models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>();

var app = builder.Build();

app.MapPost("/api/livro/cadastrar", async (Livro livro, AppDbContext db) =>
{
    await db.Livros.AddAsync(livro);
    await db.SaveChangesAsync();
    return Results.Created($"api/livro/buscar/{livro.Nome}", livro);
});

app.MapGet("/api/livro/buscar/{nome}", async (string nome, AppDbContext db) =>
{
    var livro = await db.Livros.FindAsync(nome);

    return Results.Ok(livro);
});

app.MapGet("/api/livro/listar", async (AppDbContext db) =>
{
    var livros = await db.Livros.ToListAsync();
    return Results.Ok(livros);
});

app.MapPut("/api/livro/emprestar/{nome}", async (string nome, AppDbContext db) =>
{
    var livro = await db.Livros.FindAsync(nome);
    if (livro is null) return Results.NotFound(new { message = "Livro não encontrado." });

    livro.Emprestado = true;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapPut("/api/livro/devolver/{nome}", async (string nome, AppDbContext db) =>
{
    var livro = await db.Livros.FindAsync(nome);
    if (livro is null) return Results.NotFound(new { message = "Livro não encontrado." });

    livro.Emprestado = false;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapGet("/api/livro/disponiveis", async (AppDbContext db) =>
{
    var livrosDisponiveis = await db.Livros.Where(livro => livro.Emprestado == false).ToListAsync();

    return Results.Ok(livrosDisponiveis);
});

app.MapGet("/api/livro/emprestados", async (AppDbContext db) =>
{
    var livrosDisponiveis = await db.Livros.Where(livro => livro.Emprestado == true).ToListAsync();

    return Results.Ok(livrosDisponiveis);

});

app.MapDelete("/api/livro/{nome}", async (string nome, AppDbContext db) =>
{

    var Livros = await db.Livros.FindAsync(nome);
    if (Livros == null)
    {
        return Results.NotFound("Produto não encontrado.");
    }

    db.Livros.Remove(Livros);
    await db.SaveChangesAsync();
    return Results.Ok("Produto removido com sucesso.");
});

app.Run();