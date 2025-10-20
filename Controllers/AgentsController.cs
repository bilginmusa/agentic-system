using AutoGen.Core;
using Microsoft.AspNetCore.Mvc;
using AgenticSystem.Services;
using AutoGen;
using AgenticSystem.Models;

namespace AgenticSystem.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AgentsController : ControllerBase
    {
        private readonly AgentOrchestratorService _orchestratorService;

        public AgentsController(AgentOrchestratorService orchestratorService)
        {
            _orchestratorService = orchestratorService;
        }

        [HttpPost("chat")]
        public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
        {
            var agents = _orchestratorService.BuildAgents();

            var userProxyAgent = agents.First(a => a.Name == "UserProxy");

            var adminAgent = agents.FirstOrDefault(a => a.Name == "OrchestratorAgent");


            var groupChat = new GroupChat(
                members: agents, admin: adminAgent
            );

            var manager = new GroupChatManager(
                groupChat: groupChat
            );

            var historyMessages = new List<IMessage>();

            var results = userProxyAgent.SendAsync(
                receiver: manager,
                message: request.Prompt,
                chatHistory: historyMessages
            );

            IMessage finalResult = null;

            await foreach (var message in results)
            {
                var content = message.GetContent();

                if (content.Contains("TERMINATE", StringComparison.OrdinalIgnoreCase))
                {
                    var finalContent = content.Replace("TERMINATE", "", StringComparison.OrdinalIgnoreCase).Trim();
                    return Ok(new ChatResponse { Response = finalContent });
                }
            }

            return BadRequest(new ChatResponse { Response = "Grup sohbeti, açıkça sonlandırılmadan (TERMINATE) tamamlandı veya bir yanıt üretilemedi." });
        }
    }
}