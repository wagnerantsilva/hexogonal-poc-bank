using System;
using System.Threading.Tasks;
using Moq;
using Proposta.Application.UseCases;
using Xunit;
using Proposta.Domain.Interfaces.Repositories;
using Proposta.Domain.Enums;
using PropostaEntity = Proposta.Domain.Entities.Proposta;

namespace Proposta.Tests.Application
{
    public class AlterarStatusPropostaUseCaseTest
    {
        [Fact]
        public async Task ExecuteAsync_DeveAlterarStatusQuandoPropostaExiste()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var proposta = new PropostaEntity { Id = propostaId, Status = StatusProposta.EmAnalise };
            var mockRepo = new Mock<IPropostaRepository>();
            mockRepo.Setup(r => r.ObterPorIdAsync(propostaId)).ReturnsAsync(proposta);
            mockRepo.Setup(r => r.AtualizarAsync(It.IsAny<PropostaEntity>())).Returns(Task.CompletedTask);
            var useCase = new AlterarStatusPropostaUseCase(mockRepo.Object);

            // Act
            var resultado = await useCase.ExecuteAsync(propostaId, StatusProposta.Aprovada);

            // Assert
            Assert.True(resultado);
            Assert.Equal(StatusProposta.Aprovada, proposta.Status);
            mockRepo.Verify(r => r.AtualizarAsync(proposta), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_DeveRetornarFalseQuandoPropostaNaoExiste()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var mockRepo = new Mock<IPropostaRepository>();
            mockRepo.Setup(r => r.ObterPorIdAsync(propostaId)).ReturnsAsync((PropostaEntity?)null);
            var useCase = new AlterarStatusPropostaUseCase(mockRepo.Object);

            // Act
            var resultado = await useCase.ExecuteAsync(propostaId, StatusProposta.Aprovada);

            // Assert
            Assert.False(resultado);
            mockRepo.Verify(r => r.AtualizarAsync(It.IsAny<PropostaEntity>()), Times.Never);
        }
    }
}
