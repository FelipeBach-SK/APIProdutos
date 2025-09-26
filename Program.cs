using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlite("Data Source=app.db"));

var app = builder.Build();

Produto produto = new Produto();

app.MapGet("produtos/{id}", (int id, AppDbContext db) =>
{
    var produto = db.Produtos.Find(id);
    if (produto == null)
        return Results.NotFound();
    return Results.Ok(produto);
});

app.MapPut("/produtos/{id:int}", (int id, Produto produtoAtualizado, AppDbContext db) =>
{
    var produtoExistente = db.Produtos.FirstOrDefault(p => p.Id == id);
    if (produtoExistente == null)
        return Results.NotFound($"Produto com id: {id} não encontrado.");

    produtoExistente.Nome = produtoAtualizado.Nome;
    produtoExistente.Descricao = produtoAtualizado.Descricao;
    produtoExistente.Preco = produtoAtualizado.Preco;
    produtoExistente.Estoque = produtoAtualizado.Estoque;

    db.SaveChanges();

    return Results.Ok(produtoExistente);
});

app.MapPost("/produtos", (Produto produto, AppDbContext db) =>
{
    db.Produtos.Add(produto);
    db.SaveChanges();
    return Results.Created();
});

app.MapDelete("/produtos/{id:int}", (int id, AppDbContext db) =>
{
    var produto = db.Produtos.FirstOrDefault(p => p.Id == id);
    if (produto == null)
        return Results.NotFound($"Produto com id: {id} não encontrado.");

    db.Produtos.Remove(produto);
    db.SaveChanges();

    return Results.NoContent();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();