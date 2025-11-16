using Address_Book.Domain.Models.Entities.Base;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Address_Book.Domain.Models.Entities
{
    public class ApplicationUser: IdentityUser, IBaseEntity<string>
    {

    }
}
