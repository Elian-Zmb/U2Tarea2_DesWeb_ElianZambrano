using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Data;

public sealed class ApplicationIdentityContext
    : IdentityDbContext<IdentityUser>
{
    public ApplicationIdentityContext(
        DbContextOptions<ApplicationIdentityContext> options)
        : base(options) { }
}