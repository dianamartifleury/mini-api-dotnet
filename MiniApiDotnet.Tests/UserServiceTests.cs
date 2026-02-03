using Xunit;
using MiniApiDotnet.Services;
using MiniApiDotnet.Models;

namespace MiniApiDotnet.Tests
{
    public class UserServiceTests
    {
        [Fact]
        public void CreateUser_AddsUser()
        {
            var service = new UserService();

            var user = new User
            {
                Name = "Ana",
                Email = "ana@test.com"
            };

            var result = service.Create(user);

            Assert.NotNull(result);
            Assert.Equal("Ana", result.Name);
        }
    }
}
