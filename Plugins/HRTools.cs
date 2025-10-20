using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;

namespace AgenticSystem.Plugins
{
    public class HrTools
    {
        [KernelFunction, Description("Yeni bir izin talebi oluşturur.")]
        public string CreateLeaveTool([Description("İzin talep eden kişinin ID'si.")] string employeeId, [Description("İzin başlangıç tarihi (YYYY-MM-DD).")] string startDate, [Description("İzin bitiş tarihi (YYYY-MM-DD).")] string endDate)
        {
            // Gerçek HR-API çağrısı
            return $"İzin talebiniz başarıyla kaydedilmiştir. Çalışan: {employeeId} ({startDate} - {endDate}).";
        }

        [KernelFunction, Description("Yeni bir fazla mesai kaydı oluşturur.")]
        public string CreateOvertimeTool([Description("Fazla mesai yapan kişinin ID'si.")] string employeeId, [Description("Toplam fazla mesai süresi (saat).")] int hours)
        {
            // Gerçek Overtime-API çağrısı
            return $"Fazla mesai kaydınız başarıyla yapılmıştır. Çalışan: {employeeId}. Süre: {hours} saat.";
        }
    }
}