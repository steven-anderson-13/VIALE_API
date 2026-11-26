using SAPbobsCOM;
using System.Data.Odbc;
using System.Runtime.InteropServices;
using VIALE_API.Interfaces;
using VIALE_API.Models;

namespace VIALE_API.Repositories
{
    public class FacturasRepository : IFacturasRepository
    {
        private readonly IConfiguration _configuration;
        public FacturasRepository(IConfiguration configuration)
        {
            _configuration = configuration;   
        }

        public Task<List<FacturaProveedor>> ObtenerFacturasAsync()
        {
            var facturas = new List<FacturaProveedor>();

            SAPbobsCOM.Company company = null;
            SAPbobsCOM.Recordset recordset = null;

            try
            {
                // Leer configuración SAP
                var config = _configuration.GetSection("SapB1");

                // Crear conexión SAP
                company = new SAPbobsCOM.Company
                {
                    Server = config["Server"],
                    LicenseServer = config["LicenseServer"],
                    CompanyDB = config["CompanyDB"],
                    DbServerType = (BoDataServerTypes) Convert.ToInt32(config["DbServerType"]),
                    language = (BoSuppLangs) Convert.ToInt32(config["Language"]),
                    SLDServer = config["SLDServer"],
                    UseTrusted = Convert.ToBoolean(config["UseTrusted"]),
                    UserName = config["UserName"],
                    Password = config["Password"],
                    DbUserName = config["DbUserName"],
                    DbPassword = config["DbPassword"]
                };

                // Conectar con SAP
                int resultado = company.Connect();
                if (resultado != 0)
                {
                    company.GetLastError(out int errorCode, out string errorMessage);

                    throw new Exception($"Error conectando con SAP ({errorCode}): {errorMessage}"
                    );
                }

                // Crear Recordset
                recordset = (SAPbobsCOM.Recordset) company.GetBusinessObject(BoObjectTypes.BoRecordset);

                // Consulta de facturas de proveedores
                string sql = @"
                    SELECT
                        T0.""DocEntry"",
                        T0.""DocNum"",
                        T0.""CardCode"",
                        T0.""CardName"",
                        T1.""LicTradNum"",
                        T0.""NumAtCard"",
                        T0.""DocDate"",
                        T0.""TaxDate"",
                        T0.""DocCur"",
                        T0.""CANCELED""
                    FROM OPCH T0
                    INNER JOIN OCRD T1
                        ON T1.""CardCode"" = T0.""CardCode""
                    ORDER BY T0.""DocEntry"" DESC
                    LIMIT 50";

                recordset.DoQuery(sql);

                // Recorrer resultados
                while (!recordset.EoF)
                {
                    var factura = new FacturaProveedor
                    {
                        //DocEntry = Convert.ToInt32(recordset.Fields.Item("DocEntry").Value),
                        //DocNum = Convert.ToInt32(recordset.Fields.Item("DocNum").Value),
                        //CardCode = Convert.ToString(recordset.Fields.Item("CardCode").Value) ?? string.Empty,
                        //CardName = Convert.ToString(recordset.Fields.Item("CardName").Value) ?? string.Empty,
                        //LicTradNum = Convert.ToString(recordset.Fields.Item("LicTradNum").Value) ?? string.Empty,
                        //NumAtCard = Convert.ToString(recordset.Fields.Item("NumAtCard").Value) ?? string.Empty,
                        //TaxDate = Convert.ToDateTime(recordset.Fields.Item("TaxDate").Value),
                        //DocTotal = Convert.ToDecimal(recordset.Fields.Item("DocTotal").Value),
                        //DocCur = Convert.ToString(recordset.Fields.Item("DocCur").Value) ?? string.Empty,
                        //Canceled = Convert.ToString(recordset.Fields.Item("CANCELED").Value) ?? string.Empty

                        DocEntry = Convert.ToInt32(recordset.Fields.Item("DocEntry").Value),
                        DocNum = Convert.ToInt32(recordset.Fields.Item("DocNum").Value),
                        CardCode = Convert.ToString(recordset.Fields.Item("CardCode").Value) ?? "",
                        CardName = Convert.ToString(recordset.Fields.Item("CardName").Value) ?? "",
                        LicTradNum = Convert.ToString(recordset.Fields.Item("LicTradNum").Value) ?? "",
                        NumAtCard = Convert.ToString(recordset.Fields.Item("NumAtCard").Value) ?? "",
                        TaxDate = Convert.ToDateTime(recordset.Fields.Item("TaxDate").Value),
                        DocTotal = Convert.ToDecimal(recordset.Fields.Item("DocTotal").Value),
                        DocCur = Convert.ToString(recordset.Fields.Item("DocCur").Value) ?? "",
                        Canceled = Convert.ToString(recordset.Fields.Item("CANCELED").Value) ?? ""
                    };

                    facturas.Add(factura);
                    recordset.MoveNext();
                }

                return Task.FromResult(facturas);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar facturas en SAP Business One: " + ex.Message, ex);
            }
            finally
            {
                // Liberar Recordset
                if (recordset != null && Marshal.IsComObject(recordset))
                {
                    Marshal.FinalReleaseComObject(recordset);
                }

                // Desconectar y liberar Company
                if (company != null)
                {
                    try
                    {
                        if (company.Connected)
                        {
                            company.Disconnect();
                        }
                    }
                    finally
                    {
                        if (Marshal.IsComObject(company))
                        {
                            Marshal.FinalReleaseComObject(company);
                        }
                    }
                }
            }
        }
        public async Task<List<FacturaProveedor>> ObtenerFacturasPorReferenciaAsync(string referencia, string ruc)
        {
            var facturas = new List<FacturaProveedor>();

            try
            {
                if (string.IsNullOrWhiteSpace(referencia))
                    throw new ArgumentException("Debe ingresar la referencia del proveedor.");

                if (string.IsNullOrWhiteSpace(ruc))
                    throw new ArgumentException("Debe ingresar el RUC del proveedor.");

                string connectionString = _configuration.GetConnectionString("SapHanaOdbc");

                const string sql = @"
            SELECT
                T0.""DocEntry"",
                T0.""DocNum"",
                T0.""CardCode"",
                T0.""CardName"",
                T1.""LicTradNum"",
                T0.""NumAtCard"",
                T0.""TaxDate"",
                T0.""DocTotal"",
                T0.""DocCur"",
                T0.""CANCELED""
            FROM ""TEST_VIALE_261026"".OPCH T0
            INNER JOIN ""TEST_VIALE_261026"".OCRD T1
                ON T1.""CardCode"" = T0.""CardCode""
            WHERE T0.""NumAtCard"" = ?
              AND T1.""LicTradNum"" = ?
            ORDER BY T0.""DocEntry"" DESC";

                using (var connection = new OdbcConnection(connectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new OdbcCommand(sql, connection))
                    {
                        // Los parámetros ODBC se asignan por posición.
                        command.Parameters.Add("Referencia", OdbcType.VarChar).Value = referencia.Trim();
                        command.Parameters.Add("Ruc", OdbcType.VarChar).Value = ruc.Trim();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var factura = new FacturaProveedor
                                {
                                    DocEntry = Convert.ToInt32(reader["DocEntry"]),
                                    DocNum = Convert.ToInt32(reader["DocNum"]),
                                    CardCode = Convert.ToString(reader["CardCode"]) ?? "",
                                    CardName = Convert.ToString(reader["CardName"]) ?? "",
                                    LicTradNum = Convert.ToString(reader["LicTradNum"]) ?? "",
                                    NumAtCard = Convert.ToString(reader["NumAtCard"]) ?? "",
                                    TaxDate = Convert.ToDateTime(reader["TaxDate"]),
                                    DocTotal = Convert.ToDecimal(reader["DocTotal"]),
                                    DocCur = Convert.ToString(reader["DocCur"]) ?? "",
                                    Canceled = Convert.ToString(reader["CANCELED"]) ?? ""
                                };

                                facturas.Add(factura);
                            }
                        }
                    }
                }

                return facturas;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar factura por referencia: " + ex.Message, ex);
            }
        }

        //public Task<List<FacturaProveedor>> ObtenerFacturasPorReferenciaAsync(string referencia, string ruc)
        //{
        //    var facturas = new List<FacturaProveedor>();

        //    SAPbobsCOM.Company company = null;
        //    SAPbobsCOM.Recordset recordset = null;

        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(referencia))
        //            throw new ArgumentException("Debe ingresar la referencia del proveedor.");

        //        var config = _configuration.GetSection("SapB1");

        //        // Configuración de conexión SAP
        //        company = new SAPbobsCOM.Company
        //        {
        //            Server = config["Server"],
        //            LicenseServer = config["LicenseServer"],
        //            CompanyDB = config["CompanyDB"],
        //            DbServerType = (BoDataServerTypes)Convert.ToInt32(config["DbServerType"]),
        //            language = (BoSuppLangs)Convert.ToInt32(config["Language"]),
        //            SLDServer = config["SLDServer"],
        //            UseTrusted = Convert.ToBoolean(config["UseTrusted"]),
        //            UserName = config["UserName"],
        //            Password = config["Password"],
        //            DbUserName = config["DbUserName"],
        //            DbPassword = config["DbPassword"]
        //        };

        //        // Conectar con SAP
        //        if (company.Connect() != 0)
        //        {
        //            company.GetLastError(out int errorCode, out string errorMessage);
        //            throw new Exception($"Error SAP ({errorCode}): {errorMessage}");
        //        }

        //        recordset = (SAPbobsCOM.Recordset) company.GetBusinessObject(BoObjectTypes.BoRecordset);

        //        string referenciaSql = referencia.Trim().Replace("'", "''");

        //        string sql = $@"
        //    SELECT
        //        T0.""DocEntry"",
        //        T0.""DocNum"",
        //        T0.""CardCode"",
        //        T0.""CardName"",
        //        T1.""LicTradNum"",
        //        T0.""NumAtCard"",
        //        T0.""TaxDate"",
        //        T0.""DocTotal"",
        //        T0.""DocCur"",
        //        T0.""CANCELED""
        //    FROM OPCH T0
        //    INNER JOIN OCRD T1
        //        ON T1.""CardCode"" = T0.""CardCode""
        //    WHERE T0.""NumAtCard"" = '{referenciaSql}' and T1.""LicTradNum""= '{ruc}'
        //    ORDER BY T0.""DocEntry"" DESC";

        //        recordset.DoQuery(sql);

        //        while (!recordset.EoF)
        //        {
        //            var factura = new FacturaProveedor
        //            {
        //                DocEntry = Convert.ToInt32(recordset.Fields.Item("DocEntry").Value),
        //                DocNum = Convert.ToInt32(recordset.Fields.Item("DocNum").Value),
        //                CardCode = Convert.ToString(recordset.Fields.Item("CardCode").Value) ?? "",
        //                CardName = Convert.ToString(recordset.Fields.Item("CardName").Value) ?? "",
        //                LicTradNum = Convert.ToString(recordset.Fields.Item("LicTradNum").Value) ?? "",
        //                NumAtCard = Convert.ToString(recordset.Fields.Item("NumAtCard").Value) ?? "",
        //                TaxDate = Convert.ToDateTime(recordset.Fields.Item("TaxDate").Value),
        //                DocTotal = Convert.ToDecimal(recordset.Fields.Item("DocTotal").Value),
        //                DocCur = Convert.ToString(recordset.Fields.Item("DocCur").Value) ?? "",
        //                Canceled = Convert.ToString(recordset.Fields.Item("CANCELED").Value) ?? ""
        //            };

        //            facturas.Add(factura);
        //            recordset.MoveNext();
        //        }

        //        return Task.FromResult(facturas);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error al consultar factura por referencia: " + ex.Message, ex);
        //    }
        //    finally
        //    {
        //        if (recordset != null && System.Runtime.InteropServices.Marshal.IsComObject(recordset))
        //            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(recordset);

        //        if (company != null)
        //        {
        //            try
        //            {
        //                if (company.Connected)
        //                    company.Disconnect();
        //            }
        //            finally
        //            {
        //                if (System.Runtime.InteropServices.Marshal.IsComObject(company))
        //                    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(company);
        //            }
        //        }
        //    }
        //}

        public Task<CrearFacturaProveedorResponse> CrearFacturaProveedorAsync(CrearFacturaProveedorRequest request)
        {
            SAPbobsCOM.Company company = null;
            SAPbobsCOM.Documents factura = null;

            try
            {
                var config = _configuration.GetSection("SapB1");

                // Configuración de conexión SAP
                company = new SAPbobsCOM.Company
                {
                    Server = config["Server"],
                    LicenseServer = config["LicenseServer"],
                    CompanyDB = config["CompanyDB"],
                    DbServerType = (BoDataServerTypes)Convert.ToInt32(config["DbServerType"]),
                    language = (BoSuppLangs)Convert.ToInt32(config["Language"]),
                    SLDServer = config["SLDServer"],
                    UseTrusted = Convert.ToBoolean(config["UseTrusted"]),
                    UserName = config["UserName"],
                    Password = config["Password"],
                    DbUserName = config["DbUserName"],
                    DbPassword = config["DbPassword"]
                };

                // Conectar a SAP
                if (company.Connect() != 0)
                {
                    company.GetLastError(out int errorCode, out string errorMessage);
                    throw new Exception($"Error de conexión SAP ({errorCode}): {errorMessage}");
                }

                // Validar que las líneas sean del mismo tipo:
                // Artículos o servicios.
                bool esServicio = string.IsNullOrWhiteSpace(request.Detalle[0].ItemCode);

                foreach (var item in request.Detalle)
                {
                    bool lineaServicio = string.IsNullOrWhiteSpace(item.ItemCode);

                    if (lineaServicio != esServicio)
                        throw new Exception(
                            "No se permite mezclar líneas de artículos y servicios en una misma factura.");

                    if (lineaServicio && string.IsNullOrWhiteSpace(item.AcctCode))
                        throw new Exception(
                            $"La línea {item.LineNum} no tiene código de cuenta contable.");

                    if (!lineaServicio && string.IsNullOrWhiteSpace(item.ItemCode))
                        throw new Exception(
                            $"La línea {item.LineNum} no tiene código de artículo.");
                }

                // Crear factura de proveedores
                factura = (SAPbobsCOM.Documents)company.GetBusinessObject(BoObjectTypes.oPurchaseInvoices);


                var proveedor = ObtenerProveedorPorRuc(company, request.LicTradNum);

                string cardCode = proveedor.CardCode;
                string cardName = proveedor.CardName;




                factura.CardCode = cardCode;    //consulta al OCRD
                factura.DocDate = request.DocDate;  
                factura.DocDueDate = request.DocDueDate;
                factura.TaxDate = request.TaxDate;

                if (!string.IsNullOrWhiteSpace(request.DocCur))
                    factura.DocCurrency = request.DocCur;

                factura.Comments = request.Comments ?? "";
                factura.JournalMemo = cardName ?? "";    //consulta al OCRD

                // Tipo de factura
                factura.DocType = esServicio
                    ? BoDocumentTypes.dDocument_Service
                    : BoDocumentTypes.dDocument_Items;

                // Campos de usuario
                factura.UserFields.Fields.Item("U_BPP_MDTD").Value = request.U_BPP_MDTD ?? "";
                factura.UserFields.Fields.Item("U_BPP_MDSD").Value = request.U_BPP_MDSD ?? "";
                factura.UserFields.Fields.Item("U_BPP_MDCD").Value = request.U_BPP_MDCD ?? "";

                factura.UserFields.Fields.Item("U_BPV_SERI").Value = request.U_BPP_MDSD ?? "" + "-"+ request.U_BPP_MDTD ?? "";
                factura.UserFields.Fields.Item("U_BPV_NCON2").Value = request.U_BPP_MDCD ?? "";

                factura.UserFields.Fields.Item("U_VS_NATNUM").Value = "T";
                factura.UserFields.Fields.Item("U_VS_AFEDET").Value = "N";


                string TIPO_DOC= request.U_BPP_MDTD ?? "";
                string SERIE_DOC= request.U_BPP_MDSD ?? "";
                string CORRELATIVO_DOC = request.U_BPP_MDCD ?? "";

                factura.NumAtCard = TIPO_DOC+""+ SERIE_DOC+"-"+ CORRELATIVO_DOC;

                // Agregar detalle
                for (int i = 0; i < request.Detalle.Count; i++)
                {
                    var item = request.Detalle[i];

                    if (i > 0)
                        factura.Lines.Add();

                    factura.Lines.SetCurrentLine(i);

                    if (esServicio)
                    {
                        factura.Lines.AccountCode = item.AcctCode;
                        factura.Lines.ItemDescription = item.Dscription ?? "";
                        factura.Lines.LineTotal = Convert.ToDouble(item.Price);
                    }
                    else
                    {
                        factura.Lines.ItemCode = item.ItemCode;

                        if (!string.IsNullOrWhiteSpace(item.Dscription))
                            factura.Lines.ItemDescription = item.Dscription;

                        if (!string.IsNullOrWhiteSpace(item.WhsCode))
                            factura.Lines.WarehouseCode = item.WhsCode;

                        factura.Lines.Quantity = Convert.ToDouble(item.Quantity);
                        factura.Lines.Price = Convert.ToDouble(item.Price);
                        factura.Lines.DiscountPercent = Convert.ToDouble(item.DiscPrcnt);
                    }

                    //factura.Lines.Quantity = Convert.ToDouble(item.Quantity);
                    //factura.Lines.Price = Convert.ToDouble(item.Price);
                    //factura.Lines.DiscountPercent = Convert.ToDouble(item.DiscPrcnt);

                    if (!string.IsNullOrWhiteSpace(item.Currency))
                        factura.Lines.Currency = item.Currency;

                    if (!string.IsNullOrWhiteSpace(item.TaxCode))
                    {
                        factura.Lines.TaxCode = item.TaxCode;
                        string CodImpuesto = item.TaxCode;

                        if (CodImpuesto.Equals("IEX"))
                        {
                            factura.Lines.UserFields.Fields.Item("U_BPP_OPER").Value = "I";
                        }
                        else
                        {
                            factura.Lines.UserFields.Fields.Item("U_BPP_OPER").Value = "A";
                        }

                    }
                        

                    // Centros de costo
                    if (!string.IsNullOrWhiteSpace(item.OcrCode))
                        factura.Lines.CostingCode = item.OcrCode;

                    if (!string.IsNullOrWhiteSpace(item.OcrCode2))
                        factura.Lines.CostingCode2 = item.OcrCode2;

                    if (!string.IsNullOrWhiteSpace(item.OcrCode3))
                        factura.Lines.CostingCode3 = item.OcrCode3;

                    if (!string.IsNullOrWhiteSpace(item.OcrCode4))
                        factura.Lines.CostingCode4 = item.OcrCode4;

                    if (!string.IsNullOrWhiteSpace(item.OcrCode5))
                        factura.Lines.CostingCode5 = item.OcrCode5;

                    // Unidad de medida
                    //if (!string.IsNullOrWhiteSpace(item.UomCode) && !esServicio)
                    //{
                    //    factura.Lines.UoMEntry = ObtenerUomEntry(company, item.UomCode);
                    //}


                    //factura.Lines.UserFields.Fields.Item("U_BPP_OPER").Value = "A";
                    factura.Lines.UserFields.Fields.Item("U_tipoOpT12").Value = "99";

                    string CUENTA_DESTINO= ObtenerCuentaDestino(company, item.AcctCode);
                    if (CUENTA_DESTINO.Length>0)
                    {
                        factura.Lines.UserFields.Fields.Item("U_BPP_CTAD").Value = CUENTA_DESTINO;
                    }

                    
                }

                // Registrar factura en SAP
                int resultado = factura.Add();

                if (resultado != 0)
                {
                    company.GetLastError(out int errorCode, out string errorMessage);
                    throw new Exception($"{errorCode} - {errorMessage}");
                }

                // Obtener DocEntry generado por SAP
                string nuevoDocEntry = company.GetNewObjectKey();

                if (!int.TryParse(nuevoDocEntry, out int docEntry))
                    throw new Exception("SAP creó el documento, pero no se pudo recuperar su DocEntry.");

                // Recuperar DocNum generado por SAP
                int docNum = 0;

                if (factura.GetByKey(docEntry))
                    docNum = factura.DocNum;

                var respuesta = new CrearFacturaProveedorResponse
                {
                    Success = true,
                    Mensaje = "Factura de proveedor creada correctamente en SAP.",
                    DocEntry = docEntry,
                    DocNum = docNum
                };

                return Task.FromResult(respuesta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear factura de proveedor: " + ex.Message, ex);
            }
            finally
            {
                if (factura != null && Marshal.IsComObject(factura))
                    Marshal.FinalReleaseComObject(factura);

                if (company != null)
                {
                    try
                    {
                        if (company.Connected)
                            company.Disconnect();
                    }
                    finally
                    {
                        if (Marshal.IsComObject(company))
                            Marshal.FinalReleaseComObject(company);
                    }
                }
            }
        }
        private int ObtenerUomEntry(SAPbobsCOM.Company company, string uomCode)
        {
            SAPbobsCOM.Recordset recordset = null;

            try
            {
                recordset = (SAPbobsCOM.Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);

                string uomSql = uomCode.Trim().Replace("'", "''");

                string sql = $@"
            SELECT IFNULL(""UomEntry"",'') AS ""UomEntry""
            FROM OUOM
            WHERE ""UomCode"" = '{uomSql}'";

                recordset.DoQuery(sql);

                //if (recordset.EoF)
                //    throw new Exception($"No se encontró la unidad de medida: {uomCode}");

                return Convert.ToInt32(recordset.Fields.Item("UomEntry").Value);
            }
            finally
            {
                if (recordset != null && Marshal.IsComObject(recordset))
                    Marshal.FinalReleaseComObject(recordset);
            }
        }
        private string ObtenerCuentaDestino(SAPbobsCOM.Company company, string AcctCode)
        {
            SAPbobsCOM.Recordset recordset = null;

            try
            {
                recordset = (SAPbobsCOM.Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
                string cuentaopch = AcctCode.Trim().Replace("'", "''");

                string sql = $@"
                            SELECT
                            IFNULL(T0.""U_VS_CTDS"",'') as ""U_VS_CTDS""
                            FROM OACT T0
                            WHERE 
                            T0.""U_BPP_PCTC""='N' AND
                            LEFT(T0.""AcctCode"",2)<>'99' AND
                            T0.""AcctCode""='{cuentaopch}'";

                recordset.DoQuery(sql);

                return Convert.ToString(recordset.Fields.Item("U_VS_CTDS").Value);

            }
            finally
            {
                if (recordset != null && Marshal.IsComObject(recordset))
                    Marshal.FinalReleaseComObject(recordset);
            }
        }
        public class ProveedorSAP
        {
            public string CardCode { get; set; } = "";
            public string CardName { get; set; } = "";
        }
        private ProveedorSAP ObtenerProveedorPorRuc(SAPbobsCOM.Company company, string ruc)
        {
            SAPbobsCOM.Recordset recordset = null;

            try
            {
                if (string.IsNullOrWhiteSpace(ruc))
                    throw new ArgumentException("Debe ingresar el RUC del proveedor.");

                recordset = (SAPbobsCOM.Recordset)company.GetBusinessObject(
                    BoObjectTypes.BoRecordset);

                string rucSql = ruc.Trim().Replace("'", "''");

                string sql = $@"
            SELECT
                T0.""CardCode"",
                T0.""CardName""
            FROM OCRD T0
            WHERE
                T0.""CardType"" = 'S'
                AND T0.""LicTradNum"" = '{rucSql}'";

                recordset.DoQuery(sql);

                if (recordset.EoF)
                    throw new Exception($"No se encontró un proveedor con RUC: {ruc}");

                return new ProveedorSAP
                {
                    CardCode = Convert.ToString(recordset.Fields.Item("CardCode").Value) ?? "",
                    CardName = Convert.ToString(recordset.Fields.Item("CardName").Value) ?? ""
                };
            }
            finally
            {
                if (recordset != null && Marshal.IsComObject(recordset))
                    Marshal.FinalReleaseComObject(recordset);
            }
        }





    }
}
