using System.ComponentModel.DataAnnotations;

namespace EstoqueApi.DTOs;

public record RegisterDto(
    [Required, MinLength(2)] string Nome,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Senha
);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Senha
);

public record AuthResponseDto(
    string Token,
    string Nome,
    string Email,
    string Role
);
