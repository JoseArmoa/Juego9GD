using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Entidades;
using Controladores;

public partial class Juego : Node
{
	private MazoScript _mazo;
	private List<Jugador> _jugadores = new();
	private Jugador _banca;

	// Referencias a la UI (asignadas por código en _Ready)
	private HBoxContainer _jugadoresHBox;
	private HBoxContainer _bancaHBox;
	private PackedScene _cardScene;
	private Label _labelBanca;

	// Para mapear jugadores a sus contenedores y botones
	private readonly Dictionary<Jugador, HBoxContainer> _manoContenedor = new();


	public override void _Ready()
	{
		// Referencias UI
		_bancaHBox = GetNode<HBoxContainer>("CanvasLayer/PanelRival/HBxRival");
		_jugadoresHBox = GetNode<HBoxContainer>("CanvasLayer/PanelManoJugador/HBxManoJugador");
		_labelBanca = GetNode<Label>("CanvasLayer/LblEstado");

		// Setup partida
		_mazo = new MazoScript();
		_mazo.CrearMazo();
		_mazo.Barajar();

		// Jugadores
		_banca = new Jugador("Banca", 5000, true);
		_jugadores.Add(new Jugador("Jugador 1", 500));
		_jugadores.Add(_banca);

		// Repartir 2 cartas iniciales a cada jugador
		_mazo.Repartir(_jugadores);
		_mazo.Repartir(_jugadores);
		
		// Construir UI de manos
		_cardScene = GD.Load<PackedScene>("res://Script/Views/CardView.tscn");

		

		_bancaHBox.ClearChildren();
		_manoContenedor.Clear();
		_jugadoresHBox.ClearChildren();

		_manoContenedor[_banca] = _bancaHBox;
		_manoContenedor[_jugadores[0]] = _jugadoresHBox; 

		RefrescarManos(false);



	}

	private void RefrescarManos(bool mostrarBanca = false)
	{
		// Limpia y dibuja la mano de la banca
		PintarMano(_banca, mostrarTodas: mostrarBanca);

		// Limpia y dibuja las manos de los jugadores
		foreach (var j in _jugadores.Where(x => !x.esBanca))
			PintarMano(j, mostrarTodas: true);
	}


	private void PintarMano(Jugador j, bool mostrarTodas)
	{
		var cont = _manoContenedor[j];
		cont.ClearChildren();

		foreach (var c in j.mano)
		{
			var card = _cardScene.Instantiate<CardView>();

			// Si es la banca y aún no se resolvió, mostrar carta boca abajo
			if (j.esBanca && !mostrarTodas)
			{
				card.SetCard(null); // usa Cover.png
			}
			else
			{
				card.SetCard(c); // carta visible
			}

			cont.AddChild(card);
		}
	}
}
