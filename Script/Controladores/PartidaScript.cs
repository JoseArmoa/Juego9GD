using Godot;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using Entidades;

namespace Controladores
{
	public partial class PartidaScript : Control
	{
		private MazoScript _mazo;
		private List<Jugador> _jugadores = new();
		private Jugador _banca;
		

		// Referencias a la UI (asignadas por código en _Ready)
		private HBoxContainer _bancaHBox;
		private VBoxContainer _playersVBox;
		private Button _btnRepartir;
		private Button _btnResolver;
		private RichTextLabel _log;
		private PackedScene _cardScene;
		private Label _labelBanca;

		// Para mapear jugadores a sus contenedores y botones
		private readonly Dictionary<Jugador, HBoxContainer> _manoContenedor = new();
		private readonly Dictionary<Jugador, (Button pedir, Button plantar)> _accionesJugador = new();

		public override void _Ready()
		{
			// Referencias UI
			_bancaHBox = GetNode<HBoxContainer>("Margin/VBox/PanelBanca/BancaHBox");
			_labelBanca = GetNode<Label>("Margin/VBox/PanelBanca/LblEstado");
			_playersVBox = GetNode<VBoxContainer>("Margin/VBox/PanelJugadores/PlayersVBox");
			_btnRepartir = GetNode<Button>("Margin/VBox/ButtonsHBox/BtnRepartir");
			_btnResolver = GetNode<Button>("Margin/VBox/ButtonsHBox/BtnResolver");
			_log = GetNode<RichTextLabel>("Margin/VBox/Log");
			

			_btnRepartir.Pressed += OnRepartirPressed;
			_btnResolver.Pressed += OnResolverPressed;

			// Setup partida
			_mazo = new MazoScript();
			_mazo.CrearMazo();
			_mazo.Barajar();

			// Jugadores
			_banca = new Jugador("Banca", 5000, true);
			_jugadores.Add(new Jugador("Jugador 1", 500));
			_jugadores.Add(_banca);

			// Construir UI de manos
			_cardScene = GD.Load<PackedScene>("res://Script/Views/CardView.tscn");
			ConstruirUI();
			// Repartir 2 cartas iniciales a cada jugador
			_mazo.Repartir(_jugadores);
			_mazo.Repartir(_jugadores);

			// Habilitar botones de acción
			foreach (var (pedir, plantar) in _accionesJugador.Values)
			{
				pedir.Disabled = false;
				plantar.Disabled = false;
			}

			Log("Se repartieron 2 cartas iniciales.");
			// Refrescar visualmente todas las manos
			RefrescarManos(mostrarBanca: false);
			if (ManoPide(_banca.Puntaje(), _jugadores[0].Puntaje()))
			{
				_labelBanca.Text = "BANCA PIDE CARTA";
				_banca.QuiereCartaExtra = true;
			}
			else 
			{
				_labelBanca.Text = "BANCA SE PLANTA";
			} 
		}

		private void ConstruirUI()
		{
			// Banca (una línea con cartas)
			_bancaHBox.ClearChildren();
			_manoContenedor.Clear();
			_accionesJugador.Clear();

			// Contenedor de banca
			_manoContenedor[_banca] = _bancaHBox;

			// Jugadores (cada uno su HBox + botones)
			_playersVBox.ClearChildren();

			foreach (var j in _jugadores.Where(x => !x.esBanca))
			{
				// Contenedor principal de la fila
				var line = new HBoxContainer();
				line.AddThemeConstantOverride("separation", 8);
				line.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

				// Label con el nombre del jugador
				var nameLbl = new Label { Text = j.nombre, CustomMinimumSize = new Vector2(100, 0) };
				line.AddChild(nameLbl);

				// Contenedor de la mano del jugador
				var handBox = new HBoxContainer();
				handBox.AddThemeConstantOverride("separation", 6);
				_manoContenedor[j] = handBox;
				line.AddChild(handBox);

				// Botones Pedir y Plantar
				var pedir = new Button { Text = "Pedir" };
				var plantar = new Button { Text = "Plantar" };

				// Necesitamos capturar j en una variable local para los closures
				var jugadorActual = j;
				pedir.Pressed += () => OnPedir(jugadorActual);
				plantar.Pressed += () => OnPlantar(jugadorActual);

				line.AddChild(pedir);
				line.AddChild(plantar);

				// Guardamos los botones en el diccionario
				_accionesJugador[j] = (pedir, plantar);

				// Añadimos toda la fila al VBox principal
				_playersVBox.AddChild(line);
			}

			RefrescarManos();
		}

		private void OnRepartirPressed()
		{
			_Ready();
			/*// Nueva mano si todos vacíos
			if (_jugadores.All(j => j.mano.Count == 0))
			{
				_mazo.CrearMazo();
				_mazo.Barajar();

				// Limpiar manos de todos
				foreach (var cont in _manoContenedor.Values)
					cont.ClearChildren();

				// Repartir 2 cartas iniciales a cada jugador
				_mazo.Repartir(_jugadores);
				_mazo.Repartir(_jugadores);

				// Habilitar botones de acción
				foreach (var (pedir, plantar) in _accionesJugador.Values)
				{
					pedir.Disabled = false;
					plantar.Disabled = false;
				}

				Log("Se repartieron 2 cartas iniciales.");
			}
			else
			{
				// Repartir carta extra solo a quienes la pidieron
				_mazo.Repartir(_jugadores);
				Log("Se repartió carta extra a quienes la pidieron.");
			}

			// Refrescar visualmente todas las manos
			RefrescarManos(mostrarBanca: false);
			*/
		}

		private void OnResolverPressed()
		{
			// Banca se “planta” (por ahora sin IA, ya tiene sus cartas)
			_mazo.Repartir(new List<Jugador> { _banca });
			var puntajeBanca = _banca.Puntaje();
			Log($"Banca: {puntajeBanca:0.#} puntos");

			foreach (var j in _jugadores.Where(x => !x.esBanca))
			{
				var p = j.Puntaje();
				string res = ResultadoMano(puntajeBanca, p);
				Log($"{j.nombre} {res} con {p:0.#} puntos");
			}

			// Deshabilitar botones hasta próxima mano
			foreach (var (pedir, plantar) in _accionesJugador.Values)
			{
				pedir.Disabled = true;
				plantar.Disabled = true;
			}
			RefrescarManos(mostrarBanca: true);

		}

		private void ResolverJuego() 
		{
			// Banca se “planta” (por ahora sin IA, ya tiene sus cartas)
			_mazo.Repartir(new List<Jugador> { _banca });
			var puntajeBanca = _banca.Puntaje();
			Log($"Banca: {puntajeBanca:0.#} puntos");

			_labelBanca.Text = $"Banca: {puntajeBanca:0.#} puntos" + "\r\n";


			foreach (var j in _jugadores.Where(x => !x.esBanca))
			{
				var p = j.Puntaje();
				string res = ResultadoMano(puntajeBanca, p);
				Log($"{j.nombre} {res} con {p:0.#} puntos");
				_labelBanca.Text += $"{j.nombre} {res} con {p:0.#} puntos\r\n";

			}

			// Deshabilitar botones hasta próxima mano
			foreach (var (pedir, plantar) in _accionesJugador.Values)
			{
				pedir.Disabled = true;
				plantar.Disabled = true;
			}
			RefrescarManos(mostrarBanca: true);
		}

		private void OnPedir(Jugador j)
		{
			if (j.mano.Count >= 3) return; // Máximo permitido
			j.QuiereCartaExtra = true;

			// Repartimos **solo a este jugador** inmediatamente
			_mazo.Repartir(new List<Jugador> { j });

			Log($"{j.nombre} pidió carta extra. Puntaje actual: {j.Puntaje():0.#}");
			RefrescarManos(mostrarBanca: false);

			ResolverJuego();
		}

		private void OnPlantar(Jugador j)
		{
			j.QuiereCartaExtra = false;
			j.EstaPlantado = true;
			Log($"{j.nombre} se planta con {j.Puntaje():0.#}");
			RefrescarManos();

			ResolverJuego();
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

		private bool ManoPide(double puntajeBanca, double puntajeJugador) 
		{
			if (puntajeBanca < 7 || puntajeBanca < puntajeJugador) return true;
			return false;
		}


		private string ResultadoMano(double puntajeBanca, double puntajeJugador)
		{
			if (puntajeBanca < puntajeJugador) return "Ganó";
			if (puntajeBanca > puntajeJugador) return "Perdió";
			return "Empató";
		}

		private void Log(string msg)
		{
			_log.Text += $"{msg}\n";
			GD.Print(msg);
		}
	}

	static class NodeExtensions
	{
		public static void ClearChildren(this Node node)
		{
			foreach (var child in node.GetChildren())
				child.QueueFree();
		}
	}
}
