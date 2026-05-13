using ControleEstoque.API.DTOs;

namespace ControleEstoque.API.Services
{
    public interface IFornecedorService 
    {
        Task<List<FornecedorDto>> ObterTodosAsync();
        Task<FornecedorDto?> ObterPorIdAsync(int id);
        Task<FornecedorDto> CriarAsync(CriarFornecedorDto dto);
        Task AtualizarAsync(AtualizarFornecedorDto dto);
        Task  RemoverAsync(int id );

    }
}
   