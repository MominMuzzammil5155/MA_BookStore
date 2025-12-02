using MA_BookStore.Models.Domain;
using MA_BookStore.Repositories.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace MA_BookStore.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService service;
        public GenreController(IGenreService service)
        {
            this.service = service;
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Genre model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = service.Add(model);
            if(result)
            {
                TempData["msg"] = "Added successfully.";
                return RedirectToAction(nameof(Add));
            }
            TempData["msg"] = "Error occurred.";
            return View(model);
        }


        public IActionResult Update(int id)
        {
            var record = service.FindById(id);
            return View(record);
        }

        [HttpPost]
        public IActionResult Update(Genre model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = service.Update(model);
            if (result)
            {
                TempData["msg"] = "Update successfully.";
                return RedirectToAction("GetAll");
            }
            TempData["msg"] = "Error occurred.";
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var result = service.Delete(id);
            return RedirectToAction("GetAll");
            
        
        }

        public IActionResult GetAll(int id)
        {
            var data = service.GetAll();
            return View(data);


        }
    }

}
