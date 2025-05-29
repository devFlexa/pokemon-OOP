using pokemon.Models;

Pokemon pokemon = new Pokemon()
{
    Nome = "Charizard",
    Peso = 110.5,
    Altura = 1.7,
    Tipos = new List<Tipo>
    {
        new Tipo { Nome = "Fogo" },
        new Tipo { Nome = "Voador" },
    },
    Ataques = new List<Ataque>
    {
        new Ataque
        {
            Nome = "Explosão de Fogo",
            Tipo = new Tipo { Nome = "Fogo" },
        },
        new Ataque
        {
            Nome = "FirePunch",
            Tipo = new Tipo { Nome = "Meele" },
        },
    },
};

pokemon.AprenderAtaque("Lança chama");
pokemon.Apresentar();
