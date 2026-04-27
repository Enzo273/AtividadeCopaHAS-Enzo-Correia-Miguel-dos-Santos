using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CopaHAS.Models;
using Microsoft.AspNetCore.Mvc;

// Teste comentário commit 2 

namespace CopaHAS.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JogadoresController : ControllerBase
{
       private static List<Jogador> listaJogador = new List<Jogador>
{
    new Jogador(){ Id = 1, Nome = "Daniel Alves", NumeroCamisa = 55, Posição = "Lateral Direito"},
    new Jogador(){ Id = 2, Nome = "Robinho", NumeroCamisa = 10, Posição = "Ponta Esquerda"},
    new Jogador(){ Id = 3, Nome = "Goleiro Bruno", NumeroCamisa = 1, Posição = "Goleiro"},
    new Jogador(){ Id = 4, Nome = "Ronaldinho", NumeroCamisa = 10, Posição = "Meio Campo"},
    new Jogador(){ Id = 5, Nome = "Joey Barton", NumeroCamisa = 8, Posição = "Meio Campo"},
    new Jogador(){ Id = 6, Nome = "Adam Johnson", NumeroCamisa = 11, Posição = "Ponta Esquerda"},
    new Jogador(){ Id = 7, Nome = "Neymar Jr", NumeroCamisa = 10, Posição = "Ponta Esquerda"},
    new Jogador(){ Id = 8, Nome = "Cristiano Ronaldo", NumeroCamisa = 7, Posição = "Atacante"},
    new Jogador(){ Id = 9, Nome = "Lionel Messi", NumeroCamisa = 10, Posição = "Atacante"},
    new Jogador(){ Id = 10, Nome = "Kylian Mbappé", NumeroCamisa = 7, Posição = "Atacante"},
    new Jogador(){ Id = 11, Nome = "Kevin De Bruyne", NumeroCamisa = 17, Posição = "Meio Campo"},
};
       [HttpGet("Get")]
       public IActionResult GetFirst()
        {
            return Ok(listaJogador[0]);
        }
        [HttpGet("GetAll")]
       public IActionResult ObterJogador()
        {
            List<Jogador> lista = listaJogador;
            return Ok(lista);
        }
        [HttpPost]

        public IActionResult InserirJogador(Jogador j)
        {
            listaJogador.Add(j);
            return Ok(listaJogador);
        }
        [HttpGet("GetOrdenado")]
        public IActionResult GetOrdem()
        {
            List<Jogador> listaFinal 
            = listaJogador.OrderBy(j => j.Nome).ToList();

            return Ok(listaFinal);
        }
       [HttpPut("AtualizarJogador")]
       public IActionResult Atualizar(Jogador j)
        {
         Jogador jEncontrado = listaJogador.Find(jbusca =>  jbusca.Id == j.Id)!;
         
         if(jEncontrado == null)
               return BadRequest("Jogador não encontrado");
         
         jEncontrado.Nome = j.Nome;
         jEncontrado.NumeroCamisa = j.NumeroCamisa;
         jEncontrado.Posição = j.Posição;
         jEncontrado.SeleçãoId = j.SeleçãoId;
         jEncontrado.Status = j.Status; 

         return Ok(listaJogador);
     
        }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
        {
           listaJogador.RemoveAll(j => j.Id == id );

            return Ok(listaJogador);
        }

     
     
   


[HttpGet("GetByNomeAproximado/{nome}")]

  public IActionResult GetByNomeAproximado(string nome)
{
     List<Jogador> lista = listaJogador.FindAll(j => j.Nome.ToLower().Contains(nome.ToLower()));
    return Ok(lista);
}
}
}