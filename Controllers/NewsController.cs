using Microsoft.AspNetCore.Mvc;
using NewsApi.Models;
using NewsApi.Services;
using Serilog;
using Prometheus;

namespace NewsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly NewsRepository _repo;
        private static readonly Counter CrudCounter = Metrics.CreateCounter(
            "news_crud_operations_total",
            "Số lượng thao tác CRUD trên News",
            new[] { "action" });

        public NewsController(NewsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            CrudCounter.WithLabels("read").Inc();
            Log.Information("User truy cập danh sách News");
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            CrudCounter.WithLabels("read").Inc();
            var news = _repo.GetById(id);
            if (news == null)
            {
                Log.Warning("Không tìm thấy tin có Id={Id}", id);
                return NotFound();
            }
            Log.Information("User xem chi tiết tin Id={Id}", id);
            return Ok(news);
        }

        [HttpPost]
        public IActionResult Create(News news)
        {
            CrudCounter.WithLabels("create").Inc();
            var created = _repo.Add(news);
            Log.Information("User tạo mới tin Id={Id}, Title={Title}", created.Id, created.Title);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, News updated)
        {
            CrudCounter.WithLabels("update").Inc();
            if (!_repo.Update(id, updated))
            {
                Log.Warning("Cập nhật thất bại, không tìm thấy Id={Id}", id);
                return NotFound();
            }
            Log.Information("User cập nhật tin Id={Id}", id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            CrudCounter.WithLabels("delete").Inc();
            if (!_repo.Delete(id))
            {
                Log.Warning("Xóa thất bại, không tìm thấy Id={Id}", id);
                return NotFound();
            }
            Log.Information("User đã xóa tin Id={Id}", id);
            return NoContent();
        }
    }
}
