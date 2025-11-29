using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingListBackend.Models;

namespace ShoppingListBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShoplistController : ControllerBase
    {
        //private ShoplistDbContext db;
        //ShoplistController(ShoplistDbContext _db) 
        //{ 
        //    this.db = _db;
        //}

        private ShoplistDbContext db = new();

        // Saadan kaikki tuotteet
        [HttpGet]
        public ActionResult GetAll()
        {
            var items = db.Shoplist.ToList();
            return Ok(items);
        }

        // Lisätään tuote
        [HttpPost]
        public ActionResult AddNewItem([FromBody] Shoplist item)
        {
            db.Shoplist.Add(item);
            db.SaveChanges();
            return Ok($"Added new item {item.Item}");
        }

        // Poistetaan tuote id:lla
        [HttpDelete("{id}")]
        public ActionResult DeleteItem(int id)
        {
            Shoplist? item = db.Shoplist.Find(id);
            if (item == null)
                return NotFound($"Item id-{id} not found");
            db.Shoplist.Remove(item);
            db.SaveChanges();
            return Ok($"Deleted item {item.Item}");
        }
    }
}
