using Moq;
using Xunit;
using Proposta.Application.UseCases;
using Proposta.Application.DTOs;
using Proposta.Domain.Interfaces.Repositories;
using PropostaEntity = Proposta.Domain.Entities.Proposta;

namespace Proposta.Tests.Application
{
    public class CriarPropostaUseCaseTest
    {
        [Fact]
        public async Task ExecuteAsync_DeveCriarPropostaComDadosValidos()
        {
            // Arrange
            var dto = new CriarPropostaDto { Cliente = "Cliente Teste", Valor = 1000m };
            var mockRepo = new Mock<IPropostaRepository>();
            mockRepo.Setup(r => r.AdicionarAsync(It.IsAny<PropostaEntity>())).Returns(Task.CompletedTask);
            var useCase = new CriarPropostaUseCase(mockRepo.Object);

            // Act
            var propostaCriada = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(propostaCriada);
            Assert.Equal(dto.Cliente, propostaCriada.Cliente);
            Assert.Equal(dto.Valor, propostaCriada.Valor);
            mockRepo.Verify(r => r.AdicionarAsync(It.Is<PropostaEntity>(p => p.Cliente == dto.Cliente && p.Valor == dto.Valor)), Times.Once);
        }
    }
}
