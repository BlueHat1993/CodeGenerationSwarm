using AutoGen.Core;
using AutogenAgentWorkflow.Agents;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Text.Json.Serialization;
using System.Text.Json;
using AutogenAgentWorkflow.Entities;
using System.ComponentModel.DataAnnotations;

namespace AutogenAgentWorkflow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgentsController : ControllerBase
    {

        private readonly ILogger<AgentsController> _logger;
        private readonly IAgentService _agentService;

        public AgentsController(ILogger<AgentsController> logger, IAgentService agentService)
        {
            _logger = logger;
            _agentService = agentService;
        }
        [HttpPost("CodingAgent")]
        public async Task<ActionResult<TextMessageDto>> CodeAgentEndpoint([FromBody] TextMessageDto UserInput)
        {

            try
            {
                var response = await _agentService.InvokeAgentOrc(UserInput);
                if (response == null)
                {
                    _logger.LogWarning("Agent service returned null response for input: {UserInput}", UserInput.Content);
                    return BadRequest(new { error = "No response received from agent service" });
                }
                var dto = new TextMessageDto
                {
                    Role = response.GetRole()?.ToString() ?? string.Empty,
                    Content = response.GetContent()?.ToString() ?? string.Empty,
                    Provider = response.From?.ToString() ?? string.Empty
                };

                return Ok(dto);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid argument provided to agent service: {UserInput}", UserInput.Content);
                return BadRequest(new { error = "Invalid input provided", details = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Invalid operation while invoking agent: {UserInput}", UserInput.Content);
                return StatusCode(500, new { error = "Agent service operation failed", details = ex.Message });
            }
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, "Agent service timeout for input: {UserInput}", UserInput.Content);
                return StatusCode(504, new { error = "Agent service request timed out", details = ex.Message });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed while invoking agent: {UserInput}", UserInput.Content);
                return StatusCode(502, new { error = "External service communication failed", details = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while processing agent request: {UserInput}", UserInput.Content);
                return StatusCode(500, new { error = "An unexpected error occurred", details = "Please contact support" });
            }
            


        }


        [HttpPost("PythonCodingSwarm")]
        [ProducesResponseType(typeof(SwarmResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PythonCodingSwarm([FromBody] TextMessageDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for Python coding swarm request");
                    return BadRequest(new ErrorResponseDto
                    {
                        Error = "Invalid request",
                        Details = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .ToList()
                    });
                }

                _logger.LogInformation("Processing Python coding swarm request: {Content}",
                    request.Content?.Substring(0, Math.Min(50, request.Content?.Length ?? 0)));

                var messages = await _agentService.PythonCodingSwarm(request);

                var response = new SwarmResponseDto
                {
                    Success = true,
                    MessageCount = messages.Count,
                    Messages = messages.Select(m => new MessageDto
                    {
                        Role = m.GetRole()?.ToString() ?? "Unknown",
                        Content = m.GetContent() ?? string.Empty,
                        From = m.From ?? "Unknown"
                    }).ToList(),
                    Timestamp = DateTime.UtcNow
                };

                _logger.LogInformation("Python coding swarm completed successfully with {MessageCount} messages",
                    response.MessageCount);

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument in Python coding swarm");
                return BadRequest(new ErrorResponseDto
                {
                    Error = "Invalid input",
                    Details = new List<string> { ex.Message }
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Configuration error in Python coding swarm");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponseDto
                {
                    Error = "Configuration error",
                    Details = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Python coding swarm");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponseDto
                {
                    Error = "An unexpected error occurred",
                    Details = new List<string> { "Please try again later or contact support" }
                });
            }
        }

    
        }
 
    }


