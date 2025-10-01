using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Users
{
    public interface IUserRepository
    {
        User? GetUserById(int id);
    }
}
