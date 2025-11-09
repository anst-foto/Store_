using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.DB;

[Table("table_accounts")]
public record Account()
{
    [Column("id")]
    public Guid Id { get; init; }

    [Column("login")]
    public string Login { get; init; }

    [Column("password")]
    public string Password { get; init; }
}
