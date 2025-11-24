using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApplicationDemo.Data;
using ApplicationDemo.Model;

namespace ApplicationDemo.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDemo.Data.ApplicationDemoContext _context;

        public IndexModel(ApplicationDemo.Data.ApplicationDemoContext context)
        {
            _context = context;
        }

        public IList<User> User { get;set; } = default!;

        public async Task OnGetAsync()
        {
            User = await _context.User.ToListAsync();
        }
    }
}
