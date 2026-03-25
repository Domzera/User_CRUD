using Microsoft.IdentityModel.Tokens;
using User_CRUD.Data;
using User_CRUD.DTO;
using User_CRUD.Interface;
using User_CRUD.Models;

namespace User_CRUD.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;
        private User _user;

        public UserRepository(UserDbContext context)
        {
            _context = context;
        }
        public async Task<IResult?> Add(UserDTO userDTO)
        {
            var user = new User
            {
                UserName = userDTO.Username,
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                RegisterDate = userDTO.RegisterDate,
                Active = userDTO.Active,
                Email = userDTO.Email,
                PasswordHash = userDTO.Password,
                PhoneNumber = userDTO.Phonenumber,
                Adress = new Adress
                {
                    PublicPlace = userDTO.Adress.PublicPlace,
                    Number = userDTO.Adress.Number,
                    Neighborhood = userDTO.Adress.Neighborhood,
                    City = userDTO.Adress.City,
                    State = userDTO.Adress.State,
                    ZipCode = userDTO.Adress.ZipCode,
                    Country = userDTO.Adress.Country
                }
            };

            _context.Add(user);
            Save();
            return await Task.FromResult(Results.Ok(userDTO));
        }

        public bool Delete(string id)
        {

            _user = _context.Users.Find(id);
            if (_user == null)
            {
                return false;
            }
            else
            {
                _user.Active = false;
                _context.Users.Update(_user);
                return Save();
            };
        }

        public async Task<User> GetById(string id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetByName(string name)
        {
            return  _context.Users.FirstOrDefault(u => u.UserName == name);
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0;
        }

        public bool Update(string id, UserDTO useru)
        {
            _user = _context.Users.Find(id);
            if(!useru.FirstName.IsNullOrEmpty()) _user.FirstName = useru.FirstName;
            if(!useru.LastName.IsNullOrEmpty()) _user.LastName = useru.LastName;
            if(!useru.Email.IsNullOrEmpty()) _user.Email = useru.Email;
            if(!useru.Phonenumber.IsNullOrEmpty()) _user.PhoneNumber = useru.Phonenumber;
            if(!useru.Username.IsNullOrEmpty()) _user.UserName = useru.Username;
            //if(useru.Adress.PublicPlace.IsNullOrEmpty()) _user.Adress.PublicPlace = useru.Adress.PublicPlace;
            //if(useru.Adress.Number != 0) _user.Adress.Number = useru.Adress.Number;
            //if(useru.Adress.Neighborhood.IsNullOrEmpty()) _user.Adress.Neighborhood = useru.Adress.Neighborhood;
            //if(useru.Adress.City.IsNullOrEmpty()) _user.Adress.City = useru.Adress.City;
            //if(useru.Adress.State.IsNullOrEmpty()) _user.Adress.State = useru.Adress.State;
            //if(useru.Adress.ZipCode != 0) _user.Adress.ZipCode = useru.Adress.ZipCode;
            //if(useru.Adress.Country.IsNullOrEmpty()) _user.Adress.Country = useru.Adress.Country;


            _context.Update(_user);
            return Save();
        }
    }
}
