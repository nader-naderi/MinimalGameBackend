using System.Reflection;
using DataAccessLayer.Controllers;
using DataAccessLayer.Repositories;
using DataTransferObjects.DataTransferObjects.PlayerDTOs;
using DataTransferObjects.DataTransferObjects.UserDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinimalGameDataLibrary;
using MinimalGameDataLibrary.OperationResults;
using Moq;
using ServiceLayer.Services;

namespace MinimalGameAPI.UnitTests.ControllerTests;

[TestFixture]
public class PortfolioRegressionTests
{
    [Test]
    public async Task MissingPlayerReturns404InsteadOfSuccessfulEnvelope()
    {
        var repository = new Mock<IPlayerRepository>();
        repository.Setup(r => r.GetById(99)).ReturnsAsync((PlayerData?)null);
        var controller = new PlayerController(new PlayerService(repository.Object));
        var result = await controller.GetPlayer(99);
        Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task MissingPlayerUpdateReturns404WithoutWrite()
    {
        var repository = new Mock<IPlayerRepository>();
        repository.Setup(r => r.GetById(99)).ReturnsAsync((PlayerData?)null);
        var controller = new PlayerController(new PlayerService(repository.Object));
        var result = await controller.PutPlayer(99, new PlayerInputDto { Name = "Example" });
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        repository.Verify(r => r.UpdateAsync(It.IsAny<PlayerData>()), Times.Never);
    }

    [Test]
    public async Task FailedListReturns500AndDoesNotLeakRepositoryMessage()
    {
        var repository = new Mock<IPlayerRepository>();
        repository.Setup(r => r.GetAllAsync()).ThrowsAsync(new InvalidOperationException("synthetic-internal-detail"));
        var result = await new PlayerController(new PlayerService(repository.Object)).GetPlayers();
        Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
        var response = (ObjectResult)result.Result!;
        Assert.That(response.StatusCode, Is.EqualTo(500));
        Assert.That(response.Value, Is.InstanceOf<PlayerListResponse>());
        var envelope = (PlayerListResponse)response.Value!;
        Assert.That(envelope.Success, Is.False);
        Assert.That(envelope.Message, Does.Not.Contain("synthetic-internal-detail"));
    }

    [Test]
    public async Task FailedGetReturns500Not404()
    {
        var repository = new Mock<IPlayerRepository>();
        repository.Setup(r => r.GetById(99)).ThrowsAsync(new InvalidOperationException("synthetic-internal-detail"));
        var result = await new PlayerController(new PlayerService(repository.Object)).GetPlayer(99);
        Assert.That(((ObjectResult)result.Result!).StatusCode, Is.EqualTo(500));
    }

    [Test]
    public void DeleteRouteBindsIdAndRequiresAdmin()
    {
        var method = typeof(PlayerController).GetMethod(nameof(PlayerController.DeleteAPlayer))!;
        Assert.That(method.GetCustomAttribute<HttpDeleteAttribute>()!.Template, Is.EqualTo("Delete/{id:int}"));
        Assert.That(method.GetCustomAttribute<AuthorizeAttribute>()!.Roles, Is.EqualTo("Admin"));
        var bulk = typeof(PlayerController).GetMethod(nameof(PlayerController.DeletePlayers))!;
        Assert.That(bulk.GetCustomAttribute<AuthorizeAttribute>()!.Roles, Is.EqualTo("Admin"));
    }

    [Test]
    public async Task PublicRegistrationCannotSelfAssignAdmin()
    {
        var users = new Mock<IUserRepository>();
        users.Setup(r => r.GetUserAByUsernameAsync("example")).ReturnsAsync((UserData?)null);
        users.Setup(r => r.AddUserAsync(It.IsAny<UserData>())).Returns(Task.CompletedTask);
        var token = new Mock<ITokenService>();
        var service = new AuthService(users.Object, token.Object);
        var request = new UserRegisterationDto { UserName = "example", Password = "synthetic-password", UserRole = "Admin" };
        var result = await service.RegisterUserAsync(request);
        Assert.That(result.Success, Is.True);
        users.Verify(r => r.AddUserAsync(It.Is<UserData>(u => u.Role == "User")), Times.Once);
    }

    [Test]
    public async Task RegistrationErrorWithoutInnerExceptionReturnsControlledFailure()
    {
        var users = new Mock<IUserRepository>();
        users.Setup(r => r.GetUserAByUsernameAsync(It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("synthetic-internal-detail"));
        var service = new AuthService(users.Object, Mock.Of<ITokenService>());
        var result = await service.RegisterUserAsync(new UserRegisterationDto { UserName = "example" });
        Assert.That(result.Success, Is.False);
        Assert.That(result.ErrorCode, Is.EqualTo("RegistrationError"));
        Assert.That(result.InternalErrorException, Is.Empty);
    }
}
