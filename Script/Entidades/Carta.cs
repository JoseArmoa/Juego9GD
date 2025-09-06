using Godot;
using System;

namespace Entidades
{
    public partial class Carta : Node
    {
        public string Palo { get; set; }
        public int Valor { get; set; } // 1–12

        public Carta(string palo, int valor)
        {
            Palo = palo;
            Valor = valor;
        }

        // Valor para cálculo de puntos
        public int ValorPuntaje()
        {
            //Las cartas numericas corresponden su valor numerico, las figuras 10, 11, 12 tienen un valor de 0 para el calculo de puntaje.
            return (Valor >= 10 && Valor <= 12) ? 0 : Valor; 
        }

        public bool EsFigura() => Valor >= 10 && Valor <= 12;

        public override string ToString()
        {
            string nombre = Valor switch
            {
                10 => "Sota",
                11 => "Caballo",
                12 => "Rey",
                _ => Valor.ToString()
            };
            return $"{nombre} de {Palo}";
        }

        public string ToShortString()
        {
            string nombre = Valor switch
            {
                10 => "Sota",
                11 => "Caballo",
                12 => "Rey",
                _ => Valor.ToString()
            };
            return $"{nombre}\n{Palo}";
        }

        public string GetFileName()
        {
            string nombre = Valor switch
            {
                10 => "Sota",
                11 => "Caballo",
                12 => "Rey",
                _ => Valor.ToString()
            };
            return $"{nombre}{Palo}.png"; // Ejemplo: "1Basto", "CaballoOro"
        }

    }
}
