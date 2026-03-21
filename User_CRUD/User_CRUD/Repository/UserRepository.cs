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
            //return Results.Created($"/api/user/{userDTO.Username}", userDTO);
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
            //return _context.Users.FindAsync(id);
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetByName(string name)
        {
            //return _context.Users.Where(u => u.UserName == name).FirstOrDefault();
            return await _context.Users.FindAsync(name);
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();
            return saved > 0;
        }

        public bool Update(string id, User useru)
        {
            _user = _context.Users.Find(id);
            if(useru.FirstName != null || useru.FirstName != _user.FirstName) _user.FirstName = useru.FirstName;
            if(useru.LastName != "" || useru.LastName != _user.LastName) _user.LastName = useru.LastName;
            if(useru.Email != "" || useru.Email != _user.Email) _user.Email = useru.Email;
            if(useru.PhoneNumber != "" || useru.PhoneNumber != _user.PhoneNumber) _user.PhoneNumber = useru.PhoneNumber;
            if(useru.UserName != "" || useru.UserName != _user.UserName) _user.UserName = useru.UserName;
            if(useru.Adress.PublicPlace != "" || useru.Adress.PublicPlace != _user.Adress.PublicPlace) _user.Adress.PublicPlace = useru.Adress.PublicPlace;
            if(useru.Adress.Number != null || useru.Adress.Number != _user.Adress.Number) _user.Adress.Number = useru.Adress.Number;
            if(useru.Adress.Neighborhood != "" || useru.Adress.Neighborhood != _user.Adress.Neighborhood) _user.Adress.Neighborhood = useru.Adress.Neighborhood;
            if(useru.Adress.City != "" || useru.Adress.City != _user.Adress.City) _user.Adress.City = useru.Adress.City;
            if(useru.Adress.State != "" || useru.Adress.State != _user.Adress.State) _user.Adress.State = useru.Adress.State;
            if(useru.Adress.ZipCode != null || useru.Adress.ZipCode != _user.Adress.ZipCode) _user.Adress.ZipCode = useru.Adress.ZipCode;
            if(useru.Adress.Country != "" || useru.Adress.Country != _user.Adress.Country) _user.Adress.Country = useru.Adress.Country;


            _context.Update(_user);
            return Save();
        }
    }
}
