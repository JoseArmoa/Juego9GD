using Godot;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System;
using Entidades;

namespace Controladores { 
	public partial class MazoScript
	{

		public List<Carta> mazo = new List<Carta>();
		public Random rng = new Random();

		public void CrearMazo()
		{

			String[] palos = { "Copa", "Oro", "Basto", "Espada" };
			int[] valores = { 1, 2, 3, 4, 5, 6, 7, 10, 11, 12 };

			mazo.Clear();

			foreach (var palo in palos)
			{
				foreach (var valor in valores)
				{
					mazo.Add(new Carta(palo, valor));
				}
			}
		}

		public void Barajar()
		{
			mazo = mazo.OrderBy(item => rng.Next(0, 52)).ToList();
		}

		public void Repartir(List<Jugador> Jugadores) 
		{
			foreach (var jugador in Jugadores)
			{
				if (mazo.Count == 0)
					break; // No quedan cartas

				if (jugador.mano.Count < 2 || (jugador.QuiereCartaExtra && jugador.mano.Count == 2))
				{
					jugador.AgregarCarta(mazo[0]);
					mazo.RemoveAt(0);
				}
			}
		}


	}
}
