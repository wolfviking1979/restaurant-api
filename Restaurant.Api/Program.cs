using SqlSugar;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SqlSugar + PostgreSQL
builder.Services.AddSingleton<ISqlSugarClient>(s =>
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

// app.UseHttpsRedirection(); // можно оставить, но для http-профиля не обязательно
app.UseAuthorization();
app.MapControllers();

app.Run();