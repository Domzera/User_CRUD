using Microsoft.EntityFrameworkCore;
using User_CRUD.Data;
using User_CRUD.DTO;
using User_CRUD.Models;
using User_CRUD.Repository;

namespace User_CRUD_Test
{
    [TestClass]
    public sealed class Test1
    {
        private UserDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase")
            .Options;

            return new UserDbContext(options);
        }

        [TestMethod]
        public async Task TestaSalvarEBuscarUsuarioNoBD()
        {
            // Arrange
            var contetxt = GetDbContext();
            var newUser = new UserDTO
            {
                Username = "Apelido",
                FirstName = "NomeTeste",
                LastName = "SobrenomeTeste",
                Active = true,
                Email = "teste.teste@teste.com",
                Password = "1234567890",
                Phonenumber = "1234567890",
                Adress = new Adress
                {
                    PublicPlace = "Rua Teste",
                    Number = 123,
                    Neighborhood = "Bairro Teste",
                    City = "Cidade Teste",
                    State = "Estado Teste",
                    ZipCode = 12345678,
                    Country = "País Teste"
                },
            };

            // Act
            var repository = new UserRepository(contetxt);
            await repository.Add(newUser);

            // Assert
            var userInBd = await repository.GetByName(newUser.Username);
            Assert.IsNotNull(userInBd);
            Assert.AreEqual("NomeTeste", userInBd.FirstName);
        }

        [TestMethod]
        public async Task TestaUpdateEBuscarUsuarioNoBD()
        {
            // Arrange
            var contetxt = GetDbContext();
            var UserUpdate = new UserDTO
            {
                Username = "Apelido2",
                FirstName = "nomeTeste2",
                LastName = "SobrenomeTeste2",
                Active = true,
                Email = "teste.teste2@teste.com",
                Password = "12345678902",
                Phonenumber = "12345678902",
                Adress = new Adress
                {
                    PublicPlace = "Rua Teste2",
                    Number = 234,
                    Neighborhood = "Bairro Teste2",
                    City = "Cidade Teste2",
                    State = "Estado Teste2",
                    ZipCode = 23456789,
                    Country = "País Teste2"
                },
            };

            // Act
            var repository = new UserRepository(contetxt);
            await repository.Add(UserUpdate);
            var userInBd = await repository.GetByName(UserUpdate.Username);
            var UserId = userInBd.Id;
            repository.Update(UserId, new UserDTO
            {
                FirstName = "SobrenomeUpdate"
            });

            // Assert
            Assert.AreEqual("SobrenomeUpdate", userInBd.FirstName);
        }
    }
}
