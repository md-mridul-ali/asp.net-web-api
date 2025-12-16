var builder = WebApplication.CreateBuilder(args);



var app = builder.Build();

app.UseHttpsRedirection();

//Simple Endpoints 
//Default url or root url
app.MapGet("/", ()=>{
    return "API is working";
});
//Get Endpoints
app.MapGet("/hello", ()=>{
    return "I am from get method";
});
//Post Endpoints 
app.MapPost("/hello", ()=>{
    return "I am from post method";
});
//Put Endpoints
app.MapPut("/hello", ()=>{
    return "I am from put method";
});
//Delete Endpoints
app.MapDelete("/hello", ()=>{
    return "I am from delete method";
});


app.Run();


