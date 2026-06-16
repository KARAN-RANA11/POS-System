using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PosSystem.Data;
using PosSystem.Models;

namespace PosSystem.Controllers
{
    public class UserTypeTablesController : Controller
    {
        private readonly PosSystemContext _context;

        public UserTypeTablesController(PosSystemContext context)
        {
            _context = context;
        }

        // GET: UserTypeTables
        public async Task<IActionResult> Index()
        {
            return View(await _context.UserTypeTable.ToListAsync());
        }

        // GET: UserTypeTables/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userTypeTable = await _context.UserTypeTable
                .FirstOrDefaultAsync(m => m.UserTypeID == id);
            if (userTypeTable == null)
            {
                return NotFound();
            }

            return View(userTypeTable);
        }

        // GET: UserTypeTables/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UserTypeTables/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserTypeID,UserType")] UserTypeTable userTypeTable)
        {
            if (ModelState.IsValid)
            {
                _context.Add(userTypeTable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(userTypeTable);
        }

        // GET: UserTypeTables/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userTypeTable = await _context.UserTypeTable.FindAsync(id);
            if (userTypeTable == null)
            {
                return NotFound();
            }
            return View(userTypeTable);
        }

        // POST: UserTypeTables/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserTypeID,UserType")] UserTypeTable userTypeTable)
        {
            if (id != userTypeTable.UserTypeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(userTypeTable);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserTypeTableExists(userTypeTable.UserTypeID))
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
            return View(userTypeTable);
        }

        // GET: UserTypeTables/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userTypeTable = await _context.UserTypeTable
                .FirstOrDefaultAsync(m => m.UserTypeID == id);
            if (userTypeTable == null)
            {
                return NotFound();
            }

            return View(userTypeTable);
        }

        // POST: UserTypeTables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userTypeTable = await _context.UserTypeTable.FindAsync(id);
            if (userTypeTable != null)
            {
                _context.UserTypeTable.Remove(userTypeTable);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserTypeTableExists(int id)
        {
            return _context.UserTypeTable.Any(e => e.UserTypeID == id);
        }
    }
}
