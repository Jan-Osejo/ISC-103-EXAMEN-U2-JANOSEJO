using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddTransient<IOperador, Suma>();
builder.Services.AddTransient<IOperador, Resta>();
builder.Services.AddTransient<IOperador, Multiplicacion>();
builder.Services.AddTransient<IOperador, Division>();
builder.Services.AddTransient<IOperador, Potencia>();

// Transient: cada servicio recibe un motor independiente y la pila vive solo durante Evaluar.
builder.Services.AddTransient<IRpnService, RpnService>();

var app = builder.Build();
app.MapControllers();
app.Run();
