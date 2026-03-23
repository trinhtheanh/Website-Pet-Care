using WebSitePetCare.Models;

namespace WebSitePetCare.Repositories
{
    public interface ICommentRepository
    {
        IEnumerable<Comment> GetAll();
        void Add(Comment comment);
        void Delete(int id);
        Comment GetById(int id);
        IEnumerable<Comment> GetByGuideId(int guideId);
        void Save();
        void Delete(Comment comment);
    }
}
