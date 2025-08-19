using API_RNA_Check.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_RNA_Check.Controllers;



[ApiController]
[Route("api/[controller]")]
public class RnaController : ControllerBase
{
    [HttpPost("check")]
    public async Task<IActionResult> CheckRna([FromBody] RnaRequestDto rnaSequence)
    {
        if (string.IsNullOrWhiteSpace(rnaSequence.rnaSequence))
        {
            return BadRequest("RNA sequence cannot be empty.");
        }

        // Call gouvenerment API to check the RNA number
        HttpClient httpClient = new HttpClient();
        var response = await httpClient.GetAsync("https://siva-integ1.cegedim.cloud/apim/api-asso/api/structure/" + rnaSequence.rnaSequence);
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
            return Ok(result); // Return the result from the API
        }
        else
        {
            // Gère l'erreur ici
            return StatusCode((int)response.StatusCode, "Error calling the government API: " + response.ReasonPhrase);
        }
    }
    
    
}
