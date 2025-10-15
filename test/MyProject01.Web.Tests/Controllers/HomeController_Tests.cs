using System.Threading.Tasks;
using MyProject01.Models.TokenAuth;
using MyProject01.Web.Controllers;
using Shouldly;
using Xunit;

namespace MyProject01.Web.Tests.Controllers
{
    public class HomeController_Tests: MyProject01WebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}