using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Services;
using TodoApp.Models;

namespace TodoApp.Pages.Todos
{
    public class IndexModel : PageModel
    {
        private readonly ITodoStore _store;
        [BindProperty(SupportsGet =true)]
        public string? Q { get; set; }
        [BindProperty(SupportsGet =true)]
        public TodoPriority? Priority { get; set; }
        public IEnumerable<Todo> Items { get; private set; } = Enumerable.Empty<Todo>();
        public IndexModel(ITodoStore store)
        {
            _store = store;
        }
        public void OnGet()
        {
            Items= _store.GetAll();
        }
    }
}
