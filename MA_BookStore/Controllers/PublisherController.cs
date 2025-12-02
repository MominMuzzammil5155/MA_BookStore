using MA_BookStore.Models.Domain;
using MA_BookStore.Repositories.Abstract;
using MA_BookStore.Repositories.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace MA_BookStore.Controllers
{
    public class PublisherController : Controller
    {
        private readonly IPublisherService service;
        public PublisherController(IPublisherService service)
        {
            this.service = service;
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Publisher model)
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
        public IActionResult Update(Publisher model)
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
