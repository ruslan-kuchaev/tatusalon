using tatusalon.Models;

namespace tatusalon.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Artists.Any())
            return;

        var adminUser = new User
        {
            Username = "admin",
            Email = "admin@sketch.com",
            Password = "admin123",
            IsAdmin = true
        };

        context.Users.Add(adminUser);
        context.SaveChanges();

        var artists = new[]
        {
            new Artist
            {
                Name = "Алексей",
                Description = "Профессиональные татуировки с индивидуальным подходом! Оригинальные эскизы под ваш стиль и характер. Стерильность и безопасность — только одноразовые материалы. Безболезненная техника и бережная работа. Исправление/перекрытие старых татуировок. Запишись на консультацию и воплоти свою идею в жизнь! Тату — это навсегда. Доверься профессионалу!",
                ImageUrl = "https://images.unsplash.com/photo-1568515387631-8b650bbcdb90?w=400",
                Experience = "с 2010 года",
                FavoriteStyle = "Реализм Портрет Грейвош"
            },
            new Artist
            {
                Name = "Анна",
                Description = "Специализируюсь на графике и минимализме. Создаю уникальные дизайны с вниманием к деталям.",
                ImageUrl = "https://images.unsplash.com/photo-1580489944761-15a19d654956?w=400",
                Experience = "с 2015 года",
                FavoriteStyle = "Графика Минимализм Лайнворк"
            },
            new Artist
            {
                Name = "Никита",
                Description = "Работаю в традиционных стилях. Качество и безопасность на первом месте.",
                ImageUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400",
                Experience = "с 2012 года",
                FavoriteStyle = "Традишнл Олдскул Неотрадишнл"
            },
            new Artist
            {
                Name = "Александр",
                Description = "Мастер экстремальных стилей и модификаций. Создаю смелые и яркие работы.",
                ImageUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400",
                Experience = "с 2013 года",
                FavoriteStyle = "Блэкворк Дотворк Орнаментал"
            },
            new Artist
            {
                Name = "Дмитрий",
                Description = "Специализируюсь на цветных работах и реализме. Каждая татуировка — произведение искусства.",
                ImageUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400",
                Experience = "с 2011 года",
                FavoriteStyle = "Реализм Цветной реализм Портрет"
            },
            new Artist
            {
                Name = "Анастасия",
                Description = "Создаю нежные и элегантные татуировки. Специализация на женских работах.",
                ImageUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400",
                Experience = "с 2016 года",
                FavoriteStyle = "Акварель Флористика Минимализм"
            }
        };

        context.Artists.AddRange(artists);
        context.SaveChanges();

        var works = new[]
        {
            new Work { Title = "Работа 1", ImageUrl = "https://images.unsplash.com/photo-1565058379802-bbe93b2f703a?w=400", ArtistId = 1 },
            new Work { Title = "Работа 2", ImageUrl = "https://images.unsplash.com/photo-1611501275019-9b5cda994e8d?w=400", ArtistId = 1 },
            new Work { Title = "Работа 3", ImageUrl = "https://images.unsplash.com/photo-1598371839696-5c5bb00bdc28?w=400", ArtistId = 2 },
            new Work { Title = "Работа 4", ImageUrl = "https://images.unsplash.com/photo-1590246814883-57c511a8c494?w=400", ArtistId = 2 },
            new Work { Title = "Работа 5", ImageUrl = "https://images.unsplash.com/photo-1568515387631-8b650bbcdb90?w=400", ArtistId = 3 },
            new Work { Title = "Работа 6", ImageUrl = "https://images.unsplash.com/photo-1611501275019-9b5cda994e8d?w=400", ArtistId = 3 }
        };

        context.Works.AddRange(works);
        context.SaveChanges();
    }
}
