var builder = WebApplication.CreateBuilder(args);



var app = builder.Build();


app.UseHttpsRedirection();
//Default url or root url
app.MapGet("/", ()=>{
    return "API is working";
});

app.MapGet("/hello", ()=>{
    return "I am from get method";
});

app.MapPost("/hello", ()=>{
    return "I am from post method";
});

app.MapPut("/hello", ()=>{
    return "I am from put method";
});

app.MapDelete("/hello", ()=>{
    return "I am from delete method";
});


app.Run();


