using System;

namespace DotnetDataAnnotations.WebApi.Common.Primitives;

public readonly struct Error(string code, string descriptor = "failure", ErrorType type = ErrorType.Failure)
{
    public string Code { get; } = code;
    public string Descriptor { get; } = descriptor;
    public ErrorType Type { get; } = type;
}
