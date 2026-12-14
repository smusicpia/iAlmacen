/*
 * SCRIPT DE VALIDACIÓN Y REFACTORIZACIÓN
 * ========================================
 * 
 * Este documento describe todos los cambios necesarios después de la corrección
 * de los métodos de APIService que deserializaban a DataTable.
 * 
 * CAMBIOS REALIZADOS EN APIService.cs
 * ====================================
 */

// ✅ CAMBIO 1: PostAPI_GenerarNumerosSeries() 
// Antes:  public static async Task<DataTable> PostAPI_GenerarNumerosSeries(...)
// Después: public static async Task<List<CatalogoArticuloNumeroSeries>> PostAPI_GenerarNumerosSeries(...)
//
// IMPACTO: Cualquier código que llame este método y espere un DataTable fallará
// 
// BÚSQUEDA DE REFERENCIAS:
// Buscar por: "PostAPI_GenerarNumerosSeries"
// 
// CAMBIOS REQUERIDOS EN CÓDIGO CLIENTE:
// ============================================================================
// ANTES:
//    DataTable dt = await APIService.PostAPI_GenerarNumerosSeries(...);
//    foreach(DataRow row in dt.Rows)
//    {
//        string valor = row["nombre_columna"].ToString();
//    }
//
// DESPUÉS:
//    List<CatalogoArticuloNumeroSeries> lista = await APIService.PostAPI_GenerarNumerosSeries(...);
//    foreach(var item in lista)
//    {
//        string valor = item.NombrePropiedad;
//    }


// ✅ CAMBIO 2: PostAPI_DocumentoAlmacenDetalle()
// Antes:  public static async Task<DataTable> PostAPI_DocumentoAlmacenDetalle(...)
// Después: public static async Task<List<DocumentoAlmacenDetalle>> PostAPI_DocumentoAlmacenDetalle(...)
//
// IMPACTO: Similar a cambio 1
//
// PROPIEDADES DISPONIBLES EN DocumentoAlmacenDetalle:
/*
	- id (decimal)
	- folio_documento (string)
	- serie_documento (string)
	- folio_entrada (string)
	- fecha_documento (DateTime)
	- fecha_entrada (DateTime)
	- codigo_proveedor (string)
	- tipo_documento (string)
	- taza_iva (decimal)
	- taza_exento (bool)
	- orden_compra (string)
	- area (string)
	- centro_costo (string)
	- referencia_documento (string)
	- codigo_articulo (string)
	- cantidad (decimal)
	- precio (decimal)
	- porcentaje_descuento (decimal)
	- importe_descuento (decimal)
	- iva (decimal)
	- importe (decimal)
	- tipo_articulo (string)
	- codigo_embalaje (string)
	- tipo_cambio (double)
	- costo_anterior (decimal)
	- costo_actual (decimal)
	- iva_exento (string)
	- nota_credito (string)
	- folio_nota_credito (string)
	- cantidad_devolucion (decimal)
	- diferencia_precio (decimal)
	- status_documento (string)
	- psucursal (string)
	- Aplica_Autorizacion (bool)
	- Responsable_Autorizacion (string)
	- IEPS (decimal)
	- SalidaVirtual (bool)
	- FolioOrdenRecoleccion (int)
	- Proyecto (bool)
	- Seccion (string)
	- Pasillo (int)
	- Estanteria (string)
	- Nivel (int)
	- Tarima (int)
	- Contenedor (int)
	- Control_Area (bool)
	- ImpresionControlArea (bool)
	- ControlAreaUsado (bool)
	- cc_nivel2 (string)
	- cc_nivel3 (string)
	- cc_nivel4 (string)
	- folio_cotizacion (string)
*/


// ✅ CAMBIO 3: PostAPI_DocumentoAlmacen()
// Antes:  public static async Task<DataTable> PostAPI_DocumentoAlmacen(...)
// Después: public static async Task<List<DocumentoAlmacen>> PostAPI_DocumentoAlmacen(...)
//
// IMPACTO: Similar a cambio 1 y 2
//
// PROPIEDADES DISPONIBLES EN DocumentoAlmacen:
/*
	- id (decimal)
	- folio_documento (string)
	- serie_documento (string)
	- folio_entrada (string)
	- fecha_documento (DateTime)
	- fecha_entrada (DateTime)
	- codigo_proveedor (string)
	- tipo_documento (string)
	- taza_iva (decimal)
	- iva (decimal)
	- subtotal (decimal)
	- flete (decimal)
	- ret_flete (decimal)
	- ret_iva_peso (decimal)
	- ret_iva_extranjero (decimal)
	- gastos (decimal)
	- total (decimal)
	- fecha_vencimiento (DateTime)
	- bonificacion_documento_ext (decimal)
	- bonificacion_documento (decimal)
	- bonificacion_documento_otro_ext (decimal)
	- bonificacion_documento_otro (decimal)
	- anticipo_documento (decimal)
	- saldo_documento (decimal)
	- saldo_extranjero (decimal)
	- orden_compra (string)
	- tipo_cambio (decimal)
	- credito_contado (string)
	- nacional_importacion (string)
	- ganancia_cambiaria (decimal)
	- perdida_cambiaria (decimal)
	- centro_costo (string)
	- referencia_documento (string)
	- concepto_gasto (string)
	- tipo_moneda (string)
	- pagado (bool)
	- tipo_descuento (string)
	- descuento (decimal)
	- importe_descuento_general (decimal)
	- hora_entrada (TimeSpan)
	- usuario (string)
	- nota_credito (bool)
	- folio_nota_credito (string)
	- status_documento (string)
	- fecha_cancelacion (DateTime)
	- observacion (string)
	- psucursal (string)
	- concepto_cancelacion (string)
	- fecha_captura_nota_credito (DateTime)
	- fecha_nota_credito (DateTime)
	- captura_movil (bool)
	- nombre_dispositivo (string)
	- actualizado (DateTime)
	- impreso (bool)
	- tipo_nota_credito (string)
	- folio_docto_vinculado (string)
	- serie_docto_vinculado (string)
	- fecha_docto_vinculado (DateTime)
	- SistemaCaptura (string)
	- ImporteIEPS (decimal)
	- Resico (bool)
	- FactorResico (decimal)
	- ImporteResico (decimal)
*/


/*
 * CHECKLIST DE CAMBIOS NECESARIOS
 * ================================
 */

// TODO: Buscar en TODOS los archivos .xaml.cs por estas referencias:
//
// 1. "PostAPI_GenerarNumerosSeries" - Actualizar código cliente para usar List<CatalogoArticuloNumeroSeries>
// 2. "PostAPI_DocumentoAlmacenDetalle" - Actualizar código cliente para usar List<DocumentoAlmacenDetalle>
// 3. "PostAPI_DocumentoAlmacen" - Actualizar código cliente para usar List<DocumentoAlmacen>
//
// Prioridad: ALTA - Sin esta actualización, la aplicación no compilará


/*
 * PRUEBAS RECOMENDADAS
 * ====================
 */

// 1. Verificar que la aplicación compila sin errores
// 2. Ejecutar en DEBUG y verificar que no hay excepciones en tiempo de ejecución
// 3. Probar la funcionalidad de GenerarNumerosSeries completamente
// 4. Validar que el JSON retornado de la API es deserializable correctamente
//    -> Si falla, output el JSON raw:
//       Debug.WriteLine($"JSON Response: {json}");
//
// 5. Probar en dispositivos iOS y Android
// 6. Probar casos extremos:
//    - Respuesta vacía de API ({} o [])
//    - Respuesta con propiedades adicionales no mapeadas
//    - Respuesta con valores null en propiedades opcionales


/*
 * MEJORAS FUTURAS SUGERIDAS
 * ==========================
 */

// 1. Habilitar PropertyNameCaseInsensitive en JsonSerializerOptions si la API
//    retorna nombres en diferentes casos
//
//    CAMBIO EN APIService:
//    _jsonOptions = new JsonSerializerOptions
//    {
//        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
//        PropertyNameCaseInsensitive = true,  // ← AGREGAR ESTA LÍNEA
//        WriteIndented = true
//    };

// 2. Agregar converters personalizados para tipos de datos complejos
//    (si es necesario mapear tipos especiales)

// 3. Implementar logging detallado para debugging de deserialización:
//    try
//    {
//        var result = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);
//        Debug.WriteLine($"Deserialización exitosa: {result.Count} elementos");
//        return result ?? new List<T>();
//    }
//    catch (JsonException ex)
//    {
//        Debug.WriteLine($"Error de deserialización: {ex.Message}");
//        Debug.WriteLine($"JSON: {json}");
//        throw;
//    }

// 4. Implementar validación de schema JSON para casos críticos


/*
 * REFERENCIAS DE DOCUMENTACIÓN
 * ============================
 * 
 * - System.Text.Json: https://docs.microsoft.com/es-es/dotnet/api/system.text.json
 * - JsonSerializer.Deserialize: https://docs.microsoft.com/es-es/dotnet/api/system.text.json.jsonserializer.deserialize
 * - JsonSerializerOptions: https://docs.microsoft.com/es-es/dotnet/api/system.text.json.jsonserializeroptions
 */
