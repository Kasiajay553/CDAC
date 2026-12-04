
using System;
using System.Collections.Generic;
using System.Linq;


class NewsArticle
{
    public int ArticleId { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public string Content { get; set; }

    public NewsArticle(int id, string title, string category, string content)
    {
        ArticleId = id;
        Title = title;
        Category = category;
        Content = content;
    }

    public override string ToString()
    {
        return $"ID: {ArticleId}, Title: {Title}, Category: {Category}";
    }
}

delegate void NewsEventHandler(NewsArticle article);


class NewsArticleCollection
{
    private List<NewsArticle> articles = new List<NewsArticle>();

    
    public event NewsEventHandler ArticleAdded;
    public event NewsEventHandler ArticleRemoved;

   
    public void AddArticle(NewsArticle article)
    {
        articles.Add(article);
        ArticleAdded?.Invoke(article);
    }


    public void RemoveArticle(int id)
    {
        NewsArticle article = articles.FirstOrDefault(a => a.ArticleId == id);

        if (article != null)
        {
            articles.Remove(article);
            ArticleRemoved?.Invoke(article);
        }
        else
        {
            Console.WriteLine("Article not found!");
        }
    }

 
    public void FilterByCategory(string category)
    {
        var filteredArticles = articles
            .Where(a => a.Category.Equals(
                category, StringComparison.OrdinalIgnoreCase));

        Console.WriteLine("\nNews Articles in Category: " + category);

        foreach (var article in filteredArticles)
        {
            Console.WriteLine(article);
        }
    }

   
    public void DisplayAllArticles()
    {
        Console.WriteLine("\nAll News Articles:");

        foreach (var article in articles)
        {
            Console.WriteLine(article);
        }
    }
}


class Program
{
    static void Main()
    {
        NewsArticleCollection news = new NewsArticleCollection();

        news.ArticleAdded += OnArticleAdded;
        news.ArticleRemoved += OnArticleRemoved;

       
        news.AddArticle(new NewsArticle(
            1, "AI Technology", "Technology",
            "Artificial Intelligence is growing rapidly."));

        news.AddArticle(new NewsArticle(
            2, "World Cup", "Sports",
            "The football tournament begins soon."));

        news.AddArticle(new NewsArticle(
            3, "Stock Market", "Business",
            "Stock markets show positive growth."));


        news.DisplayAllArticles();

 
        news.FilterByCategory("Technology");

        news.RemoveArticle(2);


        news.DisplayAllArticles();

        Console.ReadLine();
    }

    static void OnArticleAdded(NewsArticle article)
    {
        Console.WriteLine("\nNotification: New article added!");
        Console.WriteLine(article);
    }


    static void OnArticleRemoved(NewsArticle article)
    {
        Console.WriteLine("\nNotification: Article removed!");
        Console.WriteLine(article);
    }
}
