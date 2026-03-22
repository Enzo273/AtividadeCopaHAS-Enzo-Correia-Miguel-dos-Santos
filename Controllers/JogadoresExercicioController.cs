using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CopaHAS.Models;
using Microsoft.AspNetCore.Identity;

namespace CopaHAS.Controllers
{   
    [ApiController]
    [Route("[controller]")]
    public class JogadoresExercicioController : ControllerBase
{
    private static List<Jogador> listaJogador = new List<Jogador>()
    {
    new Jogador(){ Id = 1, Nome = "Daniel Alves", NumeroCamisa = 55, Posição = "Lateral Direito", Status = Models.Enuns.StatusJogador.Titular},
    new Jogador(){ Id = 2, Nome = "Robinho", NumeroCamisa = 10, Posição = "Ponta Esquerda", Status = Models.Enuns.StatusJogador.Titular},
    new Jogador(){ Id = 3, Nome = "Goleiro Bruno", NumeroCamisa = 1, Posição = "Goleiro", Status = Models.Enuns.StatusJogador.Titular},
    new Jogador(){ Id = 4, Nome = "Ronaldinho", NumeroCamisa = 10, Posição = "Meio Campo", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 5, Nome = "Joey Barton", NumeroCamisa = 8, Posição = "Meio Campo", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 6, Nome = "Adam Johnson", NumeroCamisa = 11, Posição = "Ponta Esquerda", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 7, Nome = "Neymar Jr", NumeroCamisa = 10, Posição = "Ponta Esquerda", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 8, Nome = "Cristiano Ronaldo", NumeroCamisa = 7, Posição = "Atacante", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 9, Nome = "Lionel Messi", NumeroCamisa = 10, Posição = "Atacante", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 10, Nome = "Kylian Mbappé", NumeroCamisa = 7, Posição = "Atacante", Status = Models.Enuns.StatusJogador.Reserva},
    new Jogador(){ Id = 11, Nome = "Kevin De Bruyne", NumeroCamisa = 17, Posição = "Meio Campo", Status = Models.Enuns.StatusJogador.Reserva},
};
//Exercicio 1 
[HttpGet("GetByNome")]
public IActionResult GetByNomeAproximado(string nome)
{
     List<Jogador> lista = listaJogador.FindAll(j => j.Nome.ToLower().Contains(nome.ToLower()));
    return Ok(lista);
}
//Exercicio 2
[HttpGet("GetTitulares")]
public IActionResult GetTitulares()
{
   
    var titulares = listaJogador.Where(j => j.Status == Models.Enuns.StatusJogador.Titular)
        .OrderByDescending(j => j.NumeroCamisa)
        .ToList();

    return Ok(titulares);
}
//Exercicio 3
[HttpGet("GetEstatistica")]
public IActionResult GetEstatistica()
{
   
    var qtd_jogadores = listaJogador.Count();
    var som_camisas = listaJogador.Sum(j => j.NumeroCamisa);
    return Ok(new{Jogadores = qtd_jogadores, Soma = som_camisas});
}
//Exercicio 4

[HttpPost]

        public IActionResult PostValidacao(Jogador jogador)
        {
            if (jogador.NumeroCamisa > 100)
            {
                return BadRequest("O numero nao pode ser maior que 100");
            }
           
            listaJogador.Add(jogador);
            return Ok(jogador);
        }
//Exercicio 5

        [HttpPost("Postnui")]

        public IActionResult PostValidacaoNome(Jogador jogador)
        {
            if (jogador.Posição != "Goleiro" && jogador.NumeroCamisa == 1)
            {
                return BadRequest("Só goleiro numero 1");
            }
           
            listaJogador.Add(jogador);
            return Ok(jogador);
        }
        
//Exercicio 6
[HttpGet("GetByStatus")]
public IActionResult GetByStatus(Models.Enuns.StatusJogador status)
{
    var lista = listaJogador
        .Where(j => j.Status == status)
        .ToList();

    return Ok(lista);
}
}

}