using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicHub_2DT.Data;

namespace MusicHub_2DT.Controllers;

public class AlbumController : Controller
{
    private readonly AppDbContext _context;

    public AlbumController(AppDbContext context)
    {
        _context = context;
    }


    public IActionResult Album()
    {
        return View("Album");
    }
}