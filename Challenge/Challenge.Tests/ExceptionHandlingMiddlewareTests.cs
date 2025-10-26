using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Challenge.Tests
{
    public class ExceptionHandlingMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_WhenNextThrowsArgumentException_ReturnsBadRequestAndProblemDetails()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ExceptionHandlingMiddleware>>();
            var mockEnv = new Mock<IWebHostEnvironment>();
            mockEnv.SetupGet(e => e.EnvironmentName).Returns("Development");

            RequestDelegate next = _ => throw new ArgumentException("Parámetro inválido");
            var middleware = new ExceptionHandlingMiddleware(next, mockLogger.Object, mockEnv.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/test";
            context.Request.Method = "GET";
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var problem = JsonSerializer.Deserialize<ProblemDetails>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.Equal(StatusCodes.Status400BadRequest, problem?.Status);
            Assert.Contains("Solicitud", problem?.Title ?? string.Empty);
            Assert.Equal("Parámetro inválido", problem?.Detail);

            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(ex => ex is ArgumentException && ex.Message == "Parámetro inválido"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_WhenNextThrowsKeyNotFoundException_ReturnsNotFoundAndProblemDetails()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ExceptionHandlingMiddleware>>();
            var mockEnv = new Mock<IWebHostEnvironment>();
            mockEnv.SetupGet(e => e.EnvironmentName).Returns("Production");

            RequestDelegate next = _ => throw new KeyNotFoundException("No existe el recurso");
            var middleware = new ExceptionHandlingMiddleware(next, mockLogger.Object, mockEnv.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/resource";
            context.Request.Method = "GET";
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var problem = JsonSerializer.Deserialize<ProblemDetails>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.Equal(StatusCodes.Status404NotFound, problem?.Status);
            Assert.Contains("Recurso", problem?.Title ?? string.Empty);
            Assert.Equal("No existe el recurso", problem?.Detail);

            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(ex => ex is KeyNotFoundException && ex.Message == "No existe el recurso"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_WhenNextThrowsUnauthorizedAccessException_ReturnsUnauthorizedAndProblemDetails()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ExceptionHandlingMiddleware>>();
            var mockEnv = new Mock<IWebHostEnvironment>();
            mockEnv.SetupGet(e => e.EnvironmentName).Returns("Production");

            RequestDelegate next = _ => throw new UnauthorizedAccessException("Acceso denegado");
            var middleware = new ExceptionHandlingMiddleware(next, mockLogger.Object, mockEnv.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/secure";
            context.Request.Method = "GET";
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var problem = JsonSerializer.Deserialize<ProblemDetails>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.Equal(StatusCodes.Status401Unauthorized, problem?.Status);
            Assert.Contains("No autorizado", problem?.Title ?? string.Empty);
            Assert.Equal("Acceso denegado", problem?.Detail);

            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(ex => ex is UnauthorizedAccessException && ex.Message == "Acceso denegado"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_WhenNextThrowsGenericException_InDevelopment_IncludesExceptionMessage()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ExceptionHandlingMiddleware>>();
            var mockEnv = new Mock<IWebHostEnvironment>();
            mockEnv.SetupGet(e => e.EnvironmentName).Returns("Development");

            RequestDelegate next = _ => throw new Exception("Error inesperado");
            var middleware = new ExceptionHandlingMiddleware(next, mockLogger.Object, mockEnv.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/err";
            context.Request.Method = "POST";
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var problem = JsonSerializer.Deserialize<ProblemDetails>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.Equal(StatusCodes.Status500InternalServerError, problem?.Status);
            Assert.Contains("Error interno", problem?.Title ?? string.Empty);
            Assert.Equal("Error inesperado", problem?.Detail);

            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.Is<Exception>(ex => ex is Exception && ex.Message == "Error inesperado"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_WhenNextThrowsGenericException_InProduction_UsesGenericDetailMessage()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<ExceptionHandlingMiddleware>>();
            var mockEnv = new Mock<IWebHostEnvironment>();
            mockEnv.SetupGet(e => e.EnvironmentName).Returns("Production");

            RequestDelegate next = _ => throw new Exception("Secret detail");
            var middleware = new ExceptionHandlingMiddleware(next, mockLogger.Object, mockEnv.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/err";
            context.Request.Method = "POST";
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
            Assert.Equal("application/problem+json", context.Response.ContentType);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
            var problem = JsonSerializer.Deserialize<ProblemDetails>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            Assert.Equal(StatusCodes.Status500InternalServerError, problem?.Status);
            Assert.Contains("Error interno", problem?.Title ?? string.Empty);
            // Verificamos que no se expuso el mensaje original y que se devolvió el mensaje genérico
            Assert.Contains("Se ha producido un error interno", problem?.Detail ?? string.Empty);

            mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}