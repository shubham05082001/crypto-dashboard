using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;

public class CryptoController : Controller
{
    public async Task<IActionResult> Index()
    {
        List<CryptoModel> cryptoList = new List<CryptoModel>();

        try
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync("http://python-api:5000/crypto");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<CryptoModel>>(json);

                    if (data != null)
                        cryptoList = data;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        return View(cryptoList);
    }

    public async Task<IActionResult> GetData()
    {
        try
        {
            using (HttpClient client = new HttpClient())
            {
                var response = await client.GetAsync("http://python-api:5000/crypto");

                if (!response.IsSuccessStatusCode)
                    return Content("[]", "application/json");

                var json = await response.Content.ReadAsStringAsync();

                // ✅ Return raw JSON directly
                return Content(json, "application/json");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return Content("[]", "application/json");
        }
    }
}