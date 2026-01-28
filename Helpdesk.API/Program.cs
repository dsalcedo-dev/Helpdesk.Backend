using Helpdesk.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentValidation.AspNetCore;
using Helpdesk.Application.Validators.Tickets;
using Helpdesk.Application.Services.Tickets;
using Helpdesk.Infrastructure.Services.Tickets;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Services
builder.Services.AddScoped<ITicketService, TicketService>();

// Controllers + FluentValidation
builder.Services.AddControllers()
    .AddFluentValidation();

// Validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateTicketRequestValidator>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
