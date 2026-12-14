using iAlmacen.Clases;
using iAlmacen.Models;
using iAlmacen.WebApi;

using Newtonsoft.Json;

using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Windows.Input;
namespace iAlmacen.ViewModels;

public class ItemsViewModel_Inventario : BaseViewModel_Inventario
{
	public ObservableCollection<Item_RegArticulo> Items { get; set; }
	public ObservableCollection<Item_Inventario> ItemsInventario { get; set; }

	public ICommand LoadItemsCommand_inventario { get; set; }
	public bool BEncontrado { get => _bEncontrado; set => _bEncontrado = value; }
	public bool MEncontrado { get => _mEncontrado; set => _mEncontrado = value; }
	public bool Aleatorio { get => _aleatorio; set => _aleatorio = value; }
	public int AleatorioCantidad { get => _aleatorioCantidad; set => _aleatorioCantidad = value; }
	private bool _bEncontrado;
	public bool benProceso;
	private bool _mEncontrado;
	private bool _aleatorio;
	private int _aleatorioCantidad;
	public string Parametros = ",,";
	public bool refaccion = false;

	public ItemsViewModel_Inventario()
	{
		Title = "Lista";
		Items = new ObservableCollection<Item_RegArticulo>();
		LoadItemsCommand_inventario = new Command(async () => await ExecuteLoadItemsCommand_Orden());
	}

	public ItemsViewModel_Inventario(string parametros)
	{
		Title = "Lista";
		ItemsInventario = new ObservableCollection<Item_Inventario>();
		LoadItemsCommand_inventario = new Command(async () => await ExecuteLoadItemsCommand_Cargar(parametros));
	}

	// Permite esperar la carga desde la pagina (el comando no es awaitable).
	public Task CargarAsync() => ExecuteLoadItemsCommand_Orden();

	private async Task ExecuteLoadItemsCommand_Orden()
	{
		bool esPull = IsBusy; // el RefreshView ya puso IsBusy=true: pull-to-refresh usa su propio spinner
		if (!esPull) IsLoading = true;
		BEncontrado = false;
		benProceso = false;
		MEncontrado = false;
		HttpResponseMessage response;
		string[] param = [];
		try
		{
			if (Parametros.Split(',').Length > 0)
			{
				param = Parametros.Split(',');
			}

			response = await SesionApi.GetAsync($"api/catalogo/Catalogo_Articulos?tProyecto={ConfigAPI.TipoProyecto}&opcion={param[0]}" +
												$"{(!string.IsNullOrEmpty(param[1]) ? $"&codigoArticulo={param[1]}" : "")}" +
												$"{(!string.IsNullOrEmpty(param[2]) ? $"&codigoFamilia={param[2]}" : "")}" +
												$"{(!string.IsNullOrEmpty(param[3]) ? $"&codigoLinea={param[3]}" : "")}" +
												$"{(!string.IsNullOrEmpty(param[4]) ? $"&codigoGrupo={param[4]}" : "")}" +
												$"{(!string.IsNullOrEmpty(param[5]) ? $"&aleatorio={param[5]}" : "")}" +
												$"{(!string.IsNullOrEmpty(param[6]) ? $"&top={param[6]}" : "")}");
			if (response.IsSuccessStatusCode)
			{
				string jsonResponse = await response.Content.ReadAsStringAsync();
				DataTable? dt = JsonConvert.DeserializeObject<DataTable>(jsonResponse);
				int i = 1;
				if (dt.Rows.Count > 0)
				{
					if (param[1].Length == 0)
					{
						Items.Clear();
					}
					foreach (DataRow r in dt.Rows)
					{
						if (r[16].ToString() == "1")
						{
							benProceso = true;
							continue;
						}

						foreach (Item_RegArticulo RegArt in Items)
						{
							if (RegArt.CodigoActual == r[1].ToString())
							{
								BEncontrado = true;
								MEncontrado = true;
								break;
							}
						}

						if (BEncontrado)
						{ continue; }

						if (Aleatorio)
							if (Items.Count == AleatorioCantidad) break;

						Items.Add(new Item_RegArticulo
						{
							index = i,
							id = int.Parse(r[0].ToString()),
							CodigoActual = r[1].ToString(),
							CodigoAnterior = r[2].ToString(),
							Descripcion = r[3].ToString(),
							ClaveFamilia = r[4].ToString(),
							ClaveLinea = r[5].ToString(),
							ClaveGrupo = r[6].ToString(),
							desc_familia = r[7].ToString(),
							desc_linea = r[8].ToString(),
							desc_grupo = r[9].ToString(),
							DescMarca = r[10].ToString(),
							DescMedida = r[11].ToString(),
							DescParte = r[12].ToString(),
							existencia = double.Parse(r[13].ToString()),
							Fisico = 0,
							Inventario = "0",
							Aplicado = "0",
							Fecha_ = DateTime.Now.ToShortDateString().ToString(),
							UnidadControl = r[14].ToString(),
							Costo = double.Parse(r[15].ToString()),
							Seccion = int.Parse(r[17].ToString().Trim()) == 1 ? r[19].ToString().Trim() : "",
							DescSeccion = int.Parse(r[17].ToString().Trim()) == 1 ? r[20].ToString().Trim() : "",
							Pasillo = int.Parse(r[17].ToString().Trim()) == 1 ? r[21].ToString().Trim() : "",
							Estanteria = int.Parse(r[17].ToString().Trim()) == 1 ? r[22].ToString().Trim() : "",
							DescEstanteria = int.Parse(r[17].ToString().Trim()) == 1 ? r[23].ToString().Trim() : "",
							Nivel = int.Parse(r[17].ToString().Trim()) == 1 ? r[24].ToString().Trim() : "",
							Tarima = int.Parse(r[17].ToString().Trim()) == 1 ? r[25].ToString().Trim() : "",
							Contenedor = int.Parse(r[17].ToString().Trim()) == 1 ? r[26].ToString().Trim() : ""
						});
						i++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"Login fallo ({SesionApi.BaseAddress}): {ex}");
		}
		finally
		{
			IsLoading = false;
			IsBusy = false;
		}
	}

	private async Task ExecuteLoadItemsCommand_Cargar(string parametros)
	{
		bool esPull = IsBusy; // el RefreshView ya puso IsBusy=true: pull-to-refresh usa su propio spinner
		if (!esPull) IsLoading = true;
		string[] param = [];
		HttpResponseMessage response;
		
		try
		{
			if (parametros.Split(',').Length > 0)
			{
				param = parametros.Split(',');
				if (param[1].Length == 0)
				{
					ItemsInventario.Clear();
				}
			}
			response = await SesionApi.GetAsync($"api/InventarioAlmacen/Inventario_Almacen?tProyecto={ConfigAPI.TipoProyecto}&usuario={param[0]}&Cerrado={param[1]}{(!string.IsNullOrEmpty(param[2]) ? $"&UsoHerramienta={param[2]}" : "")}");
			if (response.IsSuccessStatusCode)
			{
				string jsonResponse = await response.Content.ReadAsStringAsync();
				DataTable? dt = JsonConvert.DeserializeObject<DataTable>(jsonResponse);
				if (dt.Rows.Count > 0)
				{
					ItemsInventario.Clear();
					int i = 1;
					foreach (DataRow r in dt.Rows)
					{
						ItemsInventario.Add(new Item_Inventario
						{
							id = i,
							Folio = r[0].ToString(),
							Fecha = r[1].ToString().Substring(0, 10),
							NoArticulos = double.Parse(r[2].ToString()),
							Capturados = double.Parse(r[3].ToString()),
							Restantes = double.Parse(r[4].ToString())
						});
						i++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"Login fallo ({SesionApi.BaseAddress}): {ex}");
		}
		finally
		{
			IsLoading = false;
			IsBusy = false;
		}
	}
}