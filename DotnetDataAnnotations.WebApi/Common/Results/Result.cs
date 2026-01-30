using System;
using DotnetDataAnnotations.WebApi.Common.Primitives;

namespace DotnetDataAnnotations.WebApi.Common.Results;

public readonly struct ServiceResult<T>
{
    public bool IsSuccess { get; }
    public string? SuccessMessage { get; } = null;
    public T Value { get; }
    public Error[] Errors { get; }

    private ServiceResult(T value, string? message = null)
    {
        IsSuccess = true;
        Value = value;
        Errors = [];
        SuccessMessage = message ?? "processed correctly";
    }

    private ServiceResult(Error[] errors)
    {
        IsSuccess = false;
        Value = default!;
        Errors = errors;
    }

    public static ServiceResult<T> Success(T value) => new(value);
    public static ServiceResult<T> Success(T value, string? message) => new(value, message);
    public static ServiceResult<T> Failure(Error[] errors) => new(errors);
}
