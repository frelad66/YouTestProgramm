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

        // ResultRules
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.ResultRules.Include(r => r.Test);
            return View(await applicationDbContext.ToListAsync());
        }

        // ResultRules/Details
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

        // ResultRules/Create
        public IActionResult Create()
        {
            ViewData["TestId"] = new SelectList(_context.Tests, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TestId,MinScore,MaxScore,Title,Description,Recommendations,Icon")] ResultRule resultRule)
        {
            _context.Add(resultRule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ResultRules/Edit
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

        // ResultRules/Delete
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

        // ResultRules/Delete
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
