using iAlmacen.Clases;
using iAlmacen.Models;
using iAlmacen.WebApi;

using Newtonsoft.Json;

using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Windows.Input;

namespace iAlmacen.ViewModels;

public class ItemsViewModel_ResgEmpleado : BaseViewModel_Herramienta
{
    public ObservableCollection<Item_ResgEmpleado> Items { get; set; }
    public ICommand LoadItemsCommand_resgempleado { get; set; }

    public string Parametros = "";

    public ItemsViewModel_ResgEmpleado()
    {
        Title = "Lista";
        Items = new ObservableCollection<Item_ResgEmpleado>();
        LoadItemsCommand_resgempleado = new Command(async () => await ExecuteLoadItemsCommand());
    }

    private string ValidarFecha(string Valor)
    {
        string resultado = "";
        if (Valor.Length == 0)
        {
            resultado = "";
        }
        else
        {
            resultado = Valor.Substring(1, 10);
        }
        return resultado;
    }

    private async Task ExecuteLoadItemsCommand()
    {
        bool esPull = IsBusy; // el RefreshView ya puso IsBusy=true: pull-to-refresh usa su propio spinner
        if (!esPull) IsLoading = true;
        Items.Clear();
        //HttpResponseMessage response = ConfigAPI.GetAPI("GET", "api/Operacion/GET", Parametros, "wsp_ResguardosEmpleados").Result;
        //using (StreamReader reader = new StreamReader(response.Content.ReadAsStreamAsync().Result))
        //{
        //    if (response.StatusCode == HttpStatusCode.NotFound) return;
        //    string resp = reader.ReadToEnd();
        //    if (resp == "[]") return;
        //    int i = 1;
        //    DataTable dt = (DataTable)JsonConvert.DeserializeObject<DataTable>(resp);
        //    foreach (DataRow r in dt.Rows)
        //    {
        //        Items.Add(new Item_ResgEmpleado
        //        {
        //            id = i++,
        //            area = r[0].ToString(),
        //            clave = r[1].ToString(),
        //            empleado = r[2].ToString(),
        //            fecha = ValidarFecha(r[3].ToString()),
        //            articulos = int.Parse(r[4].ToString())
        //        });
        //    }
        //}

		HttpResponseMessage response;
        try
        {
			response = await SesionApi.GetAsync($"api/Operacion/Resguardos_Empleados?tProyecto={ConfigAPI.TipoProyecto}{(string.IsNullOrEmpty(Parametros) ? "" : $"&codigoArea={Parametros}")}");
			if (response.IsSuccessStatusCode)
            {
				string jsonResponse = await response.Content.ReadAsStringAsync();
				DataTable? dt = JsonConvert.DeserializeObject<DataTable>(jsonResponse);
				if (dt.Rows.Count > 0)
				{
					int i = 1;
					foreach (DataRow r in dt.Rows)
					{
						Items.Add(new Item_ResgEmpleado
						{
							id = i++,
							area = r[0].ToString(),
							clave = r[1].ToString(),
							empleado = r[2].ToString(),
							fecha = ValidarFecha(r[3].ToString()),
							articulos = int.Parse(r[4].ToString())
						});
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