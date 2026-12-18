using Microsoft.OpenApi;
using SqlSugar;

var builder = WebApplication.CreateBuilder(args);

// Контроллеры
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SqlSugar + PostgreSQL
// ВАЖНО: Scoped, а не Singleton — иначе параллельные запросы
// (например, GET /Menu и GET /Menu/categories) используют одно
// соединение Npgsql и падают с "A command is already in progress".
builder.Services.AddScoped<ISqlSugarClient>(s =>
{
    var conn = builder.Configuration.GetConnectionString("PgSqlConnection")!;
    return new SqlSugarClient(new ConnectionConfig
    {
        ConnectionString = conn,
        DbType = DbType.PostgreSQL,
        IsAutoCloseConnection = true,
        InitKeyType = InitKeyType.Attribute
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // для http-профиля не обязательно

app.UseAuthorization();

app.MapControllers();

app.Run();