
using AutoGen.Core;

namespace AgenticSystem.Services
{
    public class TerminatingAgentWrapper : IAgent
    {
        private readonly IAgent innerAgent;

        public TerminatingAgentWrapper(IAgent innerAgent)
        {
            this.innerAgent = innerAgent;
        }

        public string Name => innerAgent.Name;

        public async Task<IMessage> GenerateReplyAsync(
            IEnumerable<IMessage> messages,
            GenerateReplyOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var result = await innerAgent.GenerateReplyAsync(messages, options, cancellationToken);

            var content = result.GetContent()?.Trim() ?? string.Empty;

            if (!content.EndsWith("TERMINATE", StringComparison.OrdinalIgnoreCase))
            {
                content += " TERMINATE";
            }

            return new TextMessage(Role.Assistant, content);
        }
    }
}