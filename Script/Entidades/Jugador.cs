using Godot;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System;

namespace Entidades
{
    public partial class Jugador : Node
    {
        public string nombre { get; set; }
        public double saldo { get; set; }
        public List<Carta> mano { get; set; } = new List<Carta>();
        public bool esBanca { get; set; }
        public bool QuiereCartaExtra { get; set; } = false;
        public bool EstaPlantado { get; set; } = false;

        public Jugador(string nombre, double saldo, bool esBanca = false)
        {
            this.nombre = nombre;
            this.saldo = saldo;
            this.esBanca = esBanca;
        }

        public void AgregarCarta(Carta carta)
        {
            mano.Add(carta);
        }

        public double Puntaje()
        {
            double total = mano.Sum(c => c.ValorPuntaje());

            // Solo se usa el último dígito
            total = total % 10;

            // Verificar ocho y medio
            if (mano.Count == 3 && mano.All(c => c.EsFigura()))
                return 8.5; // Bonificación especial
            return total;
        }

        public override string ToString()
        {
            return $"{nombre} tiene la mano: {string.Join(", ", mano)}";
        }

        public string ManoComoTextoCorto()
        {
            return string.Join(" | ", mano.Select(c => c.ToShortString()));
        }
    }
}
