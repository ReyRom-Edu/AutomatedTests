using FluentAssertions;
using Library.Users;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests
{
    public class RepositoryFixture : IDisposable
    {
        public Mock<IUserRepository> mockRepository = new Mock<IUserRepository>();
        public RepositoryFixture()
        {
            mockRepository.Setup(r => r.GetUserById(1)).Returns(new User("Test", "test@test.test"));
            mockRepository.Setup(r => r.GetUserById(It.IsNotIn(1))).Returns(() => null);
        }

        public void Dispose()
        {
            
        }
    }
    public class UserServiceTests : IClassFixture<RepositoryFixture>
    {
        private readonly RepositoryFixture _fixture;

        public UserServiceTests(RepositoryFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void GetUser_WithCorrectId_ReturnsUser()
        {
            UserService service = new UserService(_fixture.mockRepository.Object);

            var user = service.GetUser(1);

            user.Should().NotBeNull();
            user.Name.Should().Be("Test");
        }

        [Fact]
        public void GetUser_WithIncorrectId_ReturnsNull()
        {
            UserService service = new UserService(_fixture.mockRepository.Object);

            var user = service.GetUser(2);

            user.Should().BeNull();
            _fixture.mockRepository.Verify(r=>r.GetUserById(It.IsNotIn(1)), Times.Once());
        }
    }
}
