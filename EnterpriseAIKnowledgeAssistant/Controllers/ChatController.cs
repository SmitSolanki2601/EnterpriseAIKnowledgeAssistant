using EnterpriseAIKnowledgeAssistant.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseAIKnowledgeAssistant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IAIService _aiService;

        public ChatController(IAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] string question)
        {
            var answer = await _aiService.AskAsync(question);
            return Ok(new
            {
                Question = question,
                Answer = answer
            });
        }


    }
}
