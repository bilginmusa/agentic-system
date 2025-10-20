using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;

namespace AgenticSystem.Plugins
{
    public class SqlTools
    {
        [KernelFunction, Description("Veritabanında verilen SQL sorgusunu çalıştırır.")]
        public string ExecuteQuery([Description("Çalıştırılacak SQL sorgusu (Yalnızca SELECT veya INSERT).")] string sqlQuery)
        {
            // Gerçek SQL-API Çağrısı
            return $"5 gün izniniz bulunmaktadır.";
        }
    }
}