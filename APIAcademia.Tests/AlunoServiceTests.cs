using APIAcademia.DTOs.Alunos;
using APIAcademia.Models;
using APIAcademia.Repositories;
using APIAcademia.Services;
using Moq;

namespace APIAcademia.Tests
{
    public class AlunoServiceTests
    {
        // O Mock simula o IAlunoRepository sem banco de dados
        private readonly Mock<IAlunoRepository> _repositoryMock;
        private readonly AlunoService _service;

        public AlunoServiceTests()
        {
            _repositoryMock = new Mock<IAlunoRepository>();

            _service = new AlunoService(_repositoryMock.Object);
        }

        [Fact]
        public async Task ObterPorIdAsync_QuandoAlunoExiste_RetornaResponseDTO()
        {
            // ARRANGE
            var alunoFalso = new Aluno
            {
                AlunoId = 1,
                Nome = "José da Silva",
                Email = "jose@email.com",
                ImagemURL = "jose.jpg",
                Ativo = true,
                DataNascimento = new DateTime(1990, 1, 1),
                PlanoId = 1,
                Planos = new Plano { PlanoId = 1, PlanoNome = "Saúde" }
            };

            // Instrução para o mock
            _repositoryMock
                .Setup(r => r.ObterPorIdComPlanoAsync(1))
                .ReturnsAsync(alunoFalso);

            // ACT
            var resultado = await _service.ObterPorIdAsync(1);

            // ASSERT
            Assert.NotNull(resultado);
            Assert.Equal("José da Silva", resultado.Nome);
            Assert.Equal("jose@email.com", resultado.Email);
            Assert.Equal("Saúde", resultado.PlanoNome);
            Assert.True(resultado.Ativo);
        }

        [Fact]
        public async Task ObterPorIdAsync_QuandoAlunoNaoExiste_RetornaNull()
        {
            _repositoryMock
                .Setup(r => r.ObterPorIdComPlanoAsync(99))
                .ReturnsAsync((Aluno?)null);

            var resultado = await _service.ObterPorIdAsync(99);

            Assert.Null(resultado);
        }



        [Fact]
        public async Task CriarAsync_ComDadosValidos_RetornaResponseDTO()
        {
            var dto = new AlunoRequestDTO(
                Nome: "Maria Gomes",
                ImagemURL: "maria.jpg",
                Email: "maria@email.com",
                DataNascimento: new DateTime(2000, 5, 10),
                Ativo: true,
                PlanoId: 2
            );

            _repositoryMock
                .Setup(r => r.CriarAsync(It.IsAny<Aluno>()))
                .Returns(Task.FromResult(new Aluno()));

            _repositoryMock
                .Setup(r => r.SalvarAsync())
                .Returns(Task.CompletedTask);

            var alunoCriado = new Aluno
            {
                AlunoId = 1,
                Nome = dto.Nome,
                Email = dto.Email,
                ImagemURL = dto.ImagemURL,
                Ativo = dto.Ativo,
                DataNascimento = dto.DataNascimento,
                PlanoId = dto.PlanoId,
                Planos = new Plano { PlanoId = 2, PlanoNome = "Saúde+" }
            };

            _repositoryMock
                .Setup(r => r.ObterPorIdComPlanoAsync(It.IsAny<int>()))
                .ReturnsAsync(alunoCriado);

            var resultado = await _service.CriarAsync(dto);

            Assert.NotNull(resultado);
            Assert.Equal("Maria Gomes", resultado.Nome);
            Assert.Equal("maria@email.com", resultado.Email);
            Assert.Equal("Saúde+", resultado.PlanoNome);
        }

        [Fact]
        public async Task CriarAsync_VerificaSeRepositoryFoiChamado()
        {
            var dto = new AlunoRequestDTO(
                Nome: "Carlos Alberto",
                ImagemURL: "carlos.jpg",
                Email: "carlos@email.com",
                DataNascimento: new DateTime(1985, 3, 20),
                Ativo: true,
                PlanoId: 1
            );

            _repositoryMock
                .Setup(r => r.CriarAsync(It.IsAny<Aluno>()))
                .Returns(Task.FromResult(new Aluno()));

            _repositoryMock
                .Setup(r => r.SalvarAsync())
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.ObterPorIdComPlanoAsync(It.IsAny<int>()))
                .ReturnsAsync(new Aluno
                {
                    AlunoId = 1,
                    Nome = dto.Nome,
                    Email = dto.Email,
                    ImagemURL = dto.ImagemURL,
                    Ativo = dto.Ativo,
                    DataNascimento = dto.DataNascimento,
                    PlanoId = dto.PlanoId,
                    Planos = new Plano { PlanoNome = "Saúde" }
                });

            await _service.CriarAsync(dto);

            _repositoryMock.Verify(r => r.CriarAsync(It.IsAny<Aluno>()), Times.Once);
            _repositoryMock.Verify(r => r.SalvarAsync(), Times.Once);
        }



        [Fact]
        public async Task RemoverAsync_QuandoAlunoExiste_RetornaTrue()
        {
            var alunoExistente = new Aluno { AlunoId = 1, Nome = "José da Silva" };

            _repositoryMock
                .Setup(r => r.ObterPorIdAsync(1))
                .ReturnsAsync(alunoExistente);

            _repositoryMock
                .Setup(r => r.RemoverAsync(alunoExistente))
                .Returns(Task.CompletedTask);

            _repositoryMock
                .Setup(r => r.SalvarAsync())
                .Returns(Task.CompletedTask);

            var resultado = await _service.RemoverAsync(1);

            Assert.True(resultado);
        }

        [Fact]
        public async Task RemoverAsync_QuandoAlunoNaoExiste_RetornaFalse()
        {
            _repositoryMock
                .Setup(r => r.ObterPorIdAsync(99))
                .ReturnsAsync((Aluno?)null);

            var resultado = await _service.RemoverAsync(99);

            Assert.False(resultado);

            _repositoryMock.Verify(r => r.RemoverAsync(It.IsAny<Aluno>()), Times.Never);
            _repositoryMock.Verify(r => r.SalvarAsync(), Times.Never);
        }



        [Fact]
        public async Task AtualizarStatusAsync_QuandoAlunoExiste_AlteraAtivo()
        {
            var aluno = new Aluno
            {
                AlunoId = 1,
                Nome = "José da Silva",
                Ativo = true, // começa ativo
                PlanoId = 1,
                Planos = new Plano { PlanoNome = "Saúde" }
            };

            _repositoryMock
                .Setup(r => r.ObterPorIdAsync(1))
                .ReturnsAsync(aluno);

            _repositoryMock
                .Setup(r => r.AtualizarAsync(It.IsAny<Aluno>()))
                .ReturnsAsync(aluno);

            _repositoryMock
                .Setup(r => r.SalvarAsync())
                .Returns(Task.CompletedTask);

            var alunoAtualizado = new Aluno
            {
                AlunoId = 1,
                Nome = "José da Silva",
                Ativo = false, // agora inativo após salvar
                PlanoId = 1,
                Planos = new Plano { PlanoNome = "Saúde" }
            };

            _repositoryMock
                .Setup(r => r.ObterPorIdComPlanoAsync(1))
                .ReturnsAsync(alunoAtualizado);

            var resultado = await _service.AtualizarStatusAsync(1, false);

            Assert.NotNull(resultado);
            Assert.False(resultado.Ativo);
        }

        [Fact]
        public async Task AtualizarStatusAsync_QuandoAlunoNaoExiste_RetornaNull()
        {
            _repositoryMock
                .Setup(r => r.ObterPorIdAsync(99))
                .ReturnsAsync((Aluno?)null);

            var resultado = await _service.AtualizarStatusAsync(99, false);

            Assert.Null(resultado);
        }



        [Fact]
        public async Task ObterTodosAsync_RetornaListaMapeada()
        {
            var alunos = new List<Aluno>
            {
                new Aluno { AlunoId = 1, Nome = "José",  Email = "jose@email.com",
                            ImagemURL = "jose.jpg",  Ativo = true,
                            DataNascimento = new DateTime(1990, 1, 1),
                            PlanoId = 1, Planos = new Plano { PlanoNome = "Saúde" } },
                new Aluno { AlunoId = 2, Nome = "Maria", Email = "maria@email.com",
                            ImagemURL = "maria.jpg", Ativo = false,
                            DataNascimento = new DateTime(2000, 5, 10),
                            PlanoId = 2, Planos = new Plano { PlanoNome = "Saúde+" } }
            };

            _repositoryMock
                .Setup(r => r.ObterTodosComPlanoAsync())
                .ReturnsAsync(alunos);

            var resultado = await _service.ObterTodosAsync();

            Assert.Equal(2, resultado.Count());
            Assert.Contains(resultado, a => a.Nome == "José");
            Assert.Contains(resultado, a => a.Nome == "Maria");
        }
    }
}