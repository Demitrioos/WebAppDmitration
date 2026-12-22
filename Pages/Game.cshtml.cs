using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebAppDmitration.Pages;

public class GameModel : PageModel
{
    // Состояние раунда живёт в компоненте GameBoard
    public void OnGet() => Console.WriteLine("Game page loaded.");
}
