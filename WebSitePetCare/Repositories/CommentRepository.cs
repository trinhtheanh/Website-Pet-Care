using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Data;
using WebSitePetCare.Models;

namespace WebSitePetCare.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Comment comment)
        {
            _context.Comments.Add(comment);
        }

        public void Delete(int id)
        {
            var comment = _context.Comments.Find(id);
            if (comment != null)
                _context.Comments.Remove(comment);
        }

        public Comment GetById(int id)
        {
            return _context.Comments.Find(id);
        }

        public IEnumerable<Comment> GetByGuideId(int guideId)
        {
            return _context.Comments
                .Where(c => c.PetCareGuideId == guideId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }
        public IEnumerable<Comment> GetByProductId(int productId)
        {
            return _context.Comments
                .Where(c => c.ProductId == productId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
        public IEnumerable<Comment> GetAll()
        {
            return _context.Comments
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }
        public void Delete(Comment comment)
        {
            _context.Comments.Remove(comment);
        }
    }
}
