using Moq;
using Xunit;
using Proposta.Application.UseCases;
using Proposta.Domain.Interfaces.Repositories;
using PropostaEntity = Proposta.Domain.Entities.Proposta;

namespace Proposta.Tests.Application
{
    public class ListarPropostasUseCaseTest
    {
        [Fact]
        public async Task ExecuteAsync_DeveRetornarTodasPropostas()
        {
            // Arrange
            var propostas = new List<PropostaEntity>
            {
                new PropostaEntity { Cliente = "Cliente 1", Valor = 100 },
                new PropostaEntity { Cliente = "Cliente 2", Valor = 200 }
            };
            var mockRepo = new Mock<IPropostaRepository>();
            mockRepo.Setup(r => r.ListarTodasAsync()).ReturnsAsync(propostas);
            var useCase = new ListarPropostasUseCase(mockRepo.Object);

            // Act
            var resultado = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2, ((List<PropostaEntity>)resultado).Count);
            Assert.Contains(resultado, p => p.Cliente == "Cliente 1" && p.Valor == 100);
            Assert.Contains(resultado, p => p.Cliente == "Cliente 2" && p.Valor == 200);
            mockRepo.Verify(r => r.ListarTodasAsync(), Times.Once);
        }
    }
}