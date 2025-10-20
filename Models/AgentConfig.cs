

namespace AgenticSystem.Models
{
    public class AgentConfig
    {
        public string Name { get; set; }
        public string Instructions { get; set; }
        public string LlmServiceId { get; set; }
        public List<string> PluginClasses { get; set; } = new();
    }

    public class LlmServiceConfig
    {
        public string ModelId { get; set; }
        public string ApiKey { get; set; }
        public string ServiceType { get; set; }
        public string Endpoint { get; set; }
        public string DeploymentName { get; set; }
    }

    public class AgentSystemConfig
    {
        public Dictionary<string, LlmServiceConfig> LlmServices { get; set; } = new();
        public List<AgentConfig> Agents { get; set; } = new();
    }
}