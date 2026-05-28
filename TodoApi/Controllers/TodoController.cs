using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Model;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TodoController : Controller
    {
        private readonly TodoContext _context;

        public TodoController(TodoContext todoContext)
        {
            _context = todoContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Todo>>> GetAll()
        {
            return await _context.Todos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Todo>> GetbyId(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
                //404：Notfound
                return NotFound();

            return todo;
        }

        [HttpPost]
        public async Task<ActionResult<Todo>> Create(Todo todo)
        {
            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();

            //「201 Created」Post処理リスポンスしたアクションをヘッダーに付ける
            return CreatedAtAction(nameof(GetbyId), new { id = todo.Id }, todo); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Todo todo)
        {
            if (id != todo.Id)
                return BadRequest();

            //Modified：変更済
            _context.Entry(todo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            //204 No Content：（成功したがレスポンスボディなし）
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
                return NotFound();

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

            //204 No Content：（成功したがレスポンスボディなし）
            return NoContent();
        }
    }
}
