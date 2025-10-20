
using AutoGen.Core;
using AutoGen.SemanticKernel;
using Microsoft.SemanticKernel;
using AgenticSystem.Models;
using System.Reflection;
using AutoGen;
using AutoGen.SemanticKernel.Extension;

namespace AgenticSystem.Services
{
    public class AgentOrchestratorService
    {
        private readonly AgentSystemConfig _config;
        private readonly IServiceProvider _serviceProvider;

        public AgentOrchestratorService(AgentSystemConfig config, IServiceProvider serviceProvider)
        {
            _config = config;
            _serviceProvider = serviceProvider;
        }

        public List<IAgent> BuildAgents()
        {
            var agents = new List<IAgent>();

            var kernelBuilder = Kernel.CreateBuilder();

            foreach (var (id, svc) in _config.LlmServices)
            {


                if (svc.ServiceType == "AzureOpenAI")
                {
                    kernelBuilder.AddAzureOpenAIChatCompletion(
                        deploymentName: svc.DeploymentName,
                        endpoint: svc.Endpoint,
                        apiKey: svc.ApiKey,
                        serviceId: id);
                }
                else if (svc.ServiceType == "OpenAI")
                {
                    kernelBuilder.AddOpenAIChatCompletion(
                        modelId: svc.ModelId,
                        apiKey: svc.ApiKey,
                        serviceId: id);
                }
            }

            var sharedKernel = kernelBuilder.Build();

            var agentNames = _config.Agents.Select(a => a.Name).ToList();

            agentNames.Add("UserProxy");

            var agentListString = string.Join(", ", agentNames);

            foreach (var agentConfig in _config.Agents)
            {
                var agentKernel = sharedKernel;

                foreach (var pluginClassName in agentConfig.PluginClasses)
                {
                    var pluginType = Assembly.GetExecutingAssembly().GetType(pluginClassName);
                    if (pluginType != null)
                    {
                        var pluginInstance = ActivatorUtilities.CreateInstance(_serviceProvider, pluginType);
                        agentKernel.Plugins.AddFromObject(pluginInstance, pluginClassName.Split('.').Last());
                    }
                }

                var systemMessage = agentConfig.Instructions;
                if (agentConfig.Name == "OrchestratorAgent")
                {
                    systemMessage = $@"Sen grup sohbetinin yöneticisisin. Görevin, SADECE BİR SONRAKİ KONUŞMACININ ADINI SEÇMEKTİR. KESİNLİKLE SOHBET CEVABI VERME.
                                Mevcut ajanlar: {agentListString}

                                * EYLEM (Oluşturma/Yönetme) gerektiren istekler için (örneğin: İzin oluştur): 'HRAgent'ı seç.
                                * VERİ SORGULAMA/RAPORLAMA (Sayı, limit, bakiye, döküm çekme) gerektiren istekler için (örneğin: **'Kaç gün iznim var?'**): **'SqlGenerationAgent'ı seç.**
                                * Genel sohbet ise: 'GeneralChatAgent'ı seç.
                                * Sohbet bittiyse: 'UserProxy'yi seç.

                                Cevabın HER ZAMAN SADECE 'From [Seçilen Ajanın Adı]' formatında OLMALIDIR. Başka hiçbir şey yazma.";
                }


                var skAgent = new SemanticKernelAgent(
                    kernel: agentKernel,
                    name: agentConfig.Name,
                    systemMessage: systemMessage,
                    settings: new PromptExecutionSettings
                    {
                        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                    }
                 ).RegisterMessageConnector().RegisterPrintMessage();


                if (agentConfig.Name != "OrchestratorAgent" && agentConfig.Name != "UserProxy")
                {
                    agents.Add(new TerminatingAgentWrapper(skAgent));
                }
                else
                {
                    agents.Add(skAgent);
                }
            }


            var userProxyAgent = new ConversableAgent(
                "UserProxy",
                "Kullanıcı temsilcisisin. İsteği CentralOrchestrator'a ilet ve cevabı al.",
                (ConversableAgentConfig?)null,
                null,
                HumanInputMode.NEVER,
                defaultReply: "TERMINATE"
            ).RegisterPrintMessage();
            agents.Add(userProxyAgent);

            return agents;
        }
    }
}