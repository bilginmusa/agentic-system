using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgenticSystem.Models
{
    public class ChatRequest
    {
        public string Prompt { get; set; }
    }

    public class ChatResponse
    {
        public string Response { get; set; }
    }
}