using System;
using DotnetDataAnnotations.WebApi.Common.Primitives;

namespace DotnetDataAnnotations.WebApi.Common.Factories;

public static class ErrorFactory
{
    public static Error Validation(string code, string descriptor)
    {
        return new Error(code, descriptor, ErrorType.Validation);
    }

    public static Error NotFound(string code, string descriptor)
    {
        return new Error(code, descriptor, ErrorType.NotFound);
    }
}
