using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;

namespace AgenticSystem.Plugins
{
    public class FinanceTools
    {
        [KernelFunction, Description("Yeni bir masraf raporu oluşturur.")]
        public string ExpenseTool([Description("Masraf raporunu sunan kişinin ID'si.")] string employeeId, [Description("Toplam masraf tutarı (para birimiyle).")] string amount, [Description("Masraf açıklaması.")] string description)
        {
            return $"Masraf raporu ({amount} - {description}) başarıyla Finans Departmanına iletilmiştir.";
        }
    }
}