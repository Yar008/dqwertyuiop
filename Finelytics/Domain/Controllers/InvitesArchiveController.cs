using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using finelytics.Models;
using finelytics.Domain;

namespace finelytics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvitesArchiveController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvitesArchiveController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/invitesarchive
        [HttpGet]
        public async Task<ActionResult<List<InvitesArchive>>> GetInvitesArchive(CancellationToken cancellationToken = default)
        {
            return await _context.InvitesArchive.ToListAsync(cancellationToken);
        }

        // GET: api/invitesarchive/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<InvitesArchive>> GetInviteArchive(int id, CancellationToken cancellationToken = default)
        {
            var inviteArchive = await _context.InvitesArchive.FindAsync([id], cancellationToken);
            if (inviteArchive == null)
                return NotFound();
            return inviteArchive;
        }

        // POST: api/invitesarchive
        [HttpPost]
        public async Task<ActionResult<InvitesArchive>> CreateInviteArchive(InvitesArchive inviteArchive, CancellationToken cancellationToken = default)
        {
            await _context.InvitesArchive.AddAsync(inviteArchive, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return CreatedAtAction(nameof(GetInviteArchive), new { id = inviteArchive.Id }, inviteArchive);
        }

        // PUT: api/invitesarchive/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGroupsPlan(int id, InvitesArchive inviteArchive, CancellationToken cancellationToken = default)
        {
            if (id != inviteArchive.Id)
                return BadRequest();

            _context.Entry(inviteArchive).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
            return NoContent();
        }

        // DELETE: api/invitesarchive/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroupsPlan(int id, CancellationToken cancellationToken = default)
        {
            var inviteArchive = await _context.InvitesArchive.FindAsync([id], cancellationToken);
            if (inviteArchive == null)
                return NotFound();

            _context.InvitesArchive.Remove(inviteArchive);
            await _context.SaveChangesAsync(cancellationToken);
            return NoContent();
        }
    }
}