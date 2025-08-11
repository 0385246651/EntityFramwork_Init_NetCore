using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EntityFramwork.models;

namespace EntityFramwork.Pages_Blog
{
    public class IndexModel : PageModel
    {
        private readonly MyBlogContext _context;
        private readonly ILogger<IndexModel> _logger;


        public IndexModel(MyBlogContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IList<Article> Article { get; set; }

        public const int ITEMs_PER_PAGE = 10;

        [BindProperty(SupportsGet = true, Name = "p")]
        public int currentPage { get; set; }

        public int countPages { get; set; }

        public async Task OnGetAsync(string SearchString)
        {
            //pagination
            int totalArticle = await _context.articles.CountAsync();

            countPages = (int)Math.Ceiling((double)totalArticle / ITEMs_PER_PAGE);

            _logger.LogInformation("Tổng số bài viết: {Total}, Trang hiện tại: {Page}, Count pages : {countPages}", totalArticle, currentPage, countPages);

            if (currentPage < 1) currentPage = 1;

            if (currentPage > countPages) currentPage = countPages;

            var qr = (from a in _context.articles
                      orderby a.Created descending
                      select a)
                     .Skip((currentPage - 1) * 10)
                     .Take(ITEMs_PER_PAGE);

            if (!string.IsNullOrEmpty(SearchString))
            {
                Article = qr.Where(a => a.Title.Contains(SearchString)).ToList();
            }
            else
            {
                Article = await qr.ToListAsync();
            }
        }



    }
}

