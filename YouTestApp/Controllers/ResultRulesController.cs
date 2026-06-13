using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YouTestApp.Models;

namespace YouTestApp.Controllers
{
    public class ResultRulesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResultRulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ResultRules
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.ResultRules.Include(r => r.Test);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: ResultRules/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultRule = await _context.ResultRules
                .Include(r => r.Test)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resultRule == null)
            {
                return NotFound();
            }

            return View(resultRule);
        }

        // GET: ResultRules/Create
        public IActionResult Create()
        {
            ViewData["TestId"] = new SelectList(_context.Tests, "Id", "Name");
            return View();
        }

        // POST: ResultRules/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TestId,MinScore,MaxScore,Title,Description,Recommendations,Icon")] ResultRule resultRule)
        {
            _context.Add(resultRule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: ResultRules/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultRule = await _context.ResultRules.FindAsync(id);
            if (resultRule == null)
            {
                return NotFound();
            }
            ViewData["TestId"] = new SelectList(_context.Tests, "Id", "Name", resultRule.TestId);
            return View(resultRule);
        }

        // POST: ResultRules/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TestId,MinScore,MaxScore,Title,Description,Recommendations,Icon")] ResultRule resultRule)
        {
            if (id != resultRule.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(resultRule);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResultRuleExists(resultRule.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TestId"] = new SelectList(_context.Tests, "Id", "Name", resultRule.TestId);
            return View(resultRule);
        }

        // GET: ResultRules/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultRule = await _context.ResultRules
                .Include(r => r.Test)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resultRule == null)
            {
                return NotFound();
            }

            return View(resultRule);
        }

        // POST: ResultRules/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resultRule = await _context.ResultRules.FindAsync(id);
            if (resultRule != null)
            {
                _context.ResultRules.Remove(resultRule);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ResultRuleExists(int id)
        {
            return _context.ResultRules.Any(e => e.Id == id);
        }
    }
}
