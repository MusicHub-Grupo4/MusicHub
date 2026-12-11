using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_2DT.Data;
using MusicHub_2DT.Models;

namespace MusicHub_2DT.Controllers;

public class AlbumController : Controller
{
     private readonly AppDbContext _context;

    public AlbumController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Album()
    {
        var Album = await _context.Album
        .Include(a => a.IdUsuarioNavigation)
        .Include(a => a.Art)

        

        if(IdAlbum != null)
        {
            
        }

        return View("Album");
    }
}