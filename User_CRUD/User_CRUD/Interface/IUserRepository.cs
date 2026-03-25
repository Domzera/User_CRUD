using User_CRUD.DTO;
using User_CRUD.Models;

namespace User_CRUD.Interface
{
    public interface IUserRepository
    {
        Task <IResult> Add(UserDTO userDTO);
        bool Update(string id,UserDTO user);
        bool Delete(string id);
        bool Save();
        Task<User> GetById(string id);
        Task<User> GetByName(string name);
    }
}
