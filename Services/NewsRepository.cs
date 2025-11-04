using NewsApi.Models;

namespace NewsApi.Services
{
    public class NewsRepository
    {
        private readonly List<News> _newsList = new();
        private int _idCounter = 1;

        public IEnumerable<News> GetAll() => _newsList;
        public News? GetById(int id) => _newsList.FirstOrDefault(n => n.Id == id);

        public News Add(News news)
        {
            news.Id = _idCounter++;
            _newsList.Add(news);
            return news;
        }

        public bool Update(int id, News updated)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            existing.Title = updated.Title;
            existing.Content = updated.Content;
            return true;
        }

        public bool Delete(int id)
        {
            var news = GetById(id);
            if (news == null) return false;
            _newsList.Remove(news);
            return true;
        }
    }
}
