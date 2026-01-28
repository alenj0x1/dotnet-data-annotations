using System;

namespace DotnetDataAnnotations.WebApi.Models.Responses;

public class GenericResponse<T>
{
    public string Message { get; set; } = "ok";
    public bool Ok { get; set; } = true;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = [];
}
