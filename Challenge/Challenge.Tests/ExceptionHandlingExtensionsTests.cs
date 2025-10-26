using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Challenge.Tests
{
    public class ExceptionHandlingExtensionsTests
    {
        [Fact]
        public void UseCustomExceptionHandler_CallsUseMiddlewareOnBuilder_AndReturnsBuilder()
        {
            // Arrange
            var mockApp = new Mock<IApplicationBuilder>();
            mockApp.Setup(a => a.Properties).Returns(new Dictionary<string, object?>());
            mockApp.Setup(a => a.ApplicationServices).Returns(new ServiceCollection().BuildServiceProvider());

            // Capture the delegate passed to Use (optional, not asserted deeply)
            Func<RequestDelegate, RequestDelegate>? capturedDelegate = null;
            mockApp
                .Setup(a => a.Use(It.IsAny<Func<RequestDelegate, RequestDelegate>>()))
                .Callback<Func<RequestDelegate, RequestDelegate>>(d => capturedDelegate = d)
                .Returns(mockApp.Object);

            // Act
            var result = mockApp.Object.UseCustomExceptionHandler();

            // Assert
            Assert.Same(mockApp.Object, result);
            mockApp.Verify(a => a.Use(It.IsAny<Func<RequestDelegate, RequestDelegate>>()), Times.Once);
            Assert.NotNull(capturedDelegate); // se aseguró que se pasó un middleware
        }

        [Fact]
        public void UseCustomExceptionHandler_NullBuilder_ThrowsArgumentNullException()
        {
            // Act / Assert
            Assert.Throws<ArgumentNullException>(() => ExceptionHandlingExtensions.UseCustomExceptionHandler(null!));
        }
    }
}