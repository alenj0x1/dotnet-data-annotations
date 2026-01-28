using System;
using System.ComponentModel.DataAnnotations;
using DotnetDataAnnotations.WebApi.Utility;

namespace DotnetDataAnnotations.WebApi.Models.Requests.User;

public class UserCreateRequest
{
    [Required(ErrorMessage = Constants.ValidationPropertyRequired)]
    public string Username { get; set; } = null!;
    [Required(ErrorMessage = Constants.ValidationPropertyRequired)]
    public string DisplayName { get; set; } = null!;
    [Required(ErrorMessage = Constants.ValidationPropertyRequired)]
    public string Password { get; set; } = null!;
}
