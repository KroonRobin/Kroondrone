using KroonDrone.Web.Models;

namespace KroonDrone.Web.Data;

public static class SeedData
{
    // The four services, only added when there are none yet
    public static void AddServices(AppDbContext db)
    {
        if (db.Posts.Any(p => p.IsService)) return;

        db.Posts.AddRange(
            new Post
            {
                Title = "Professionele dronevideo",
                Slug = "professionele-dronevideo",
                Summary = "Dynamische luchtbeelden van bedrijfspanden, bouwprojecten en evenementen, voor websites, social media en presentaties.",
                BodyMarkdown = "[Hier komt de tekst over deze dienst.]",
                CoverImagePath = "/images/drone-image.webp",
                IsService = true,
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Title = "Luchtfotografie",
                Slug = "luchtfotografie",
                Summary = "Een locatie vanuit de lucht bekijken geeft vaak een compleet ander beeld dan fotografie vanaf de grond.",
                BodyMarkdown = "[Hier komt de tekst over deze dienst.]",
                CoverImagePath = "/images/milieustraat.jpeg",
                IsService = true,
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Title = "Drone Inspecties",
                Slug = "drone-inspecties",
                Summary = "Sommige locaties zijn lastig, tijdrovend of risicovol om vanaf de grond te inspecteren.",
                BodyMarkdown = "[Hier komt de tekst over deze dienst.]",
                CoverImagePath = "/images/drone-image.webp",
                IsService = true,
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 3, 12, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Title = "Thermografische Inspecties",
                Slug = "thermografische-inspecties",
                Summary = "Met een warmtebeeldcamera kan een drone temperatuurverschillen zichtbaar maken die met het blote oog niet te zien zijn.",
                BodyMarkdown = "[Hier komt de tekst over deze dienst.]",
                CoverImagePath = "/images/thermal-img.webp",
                IsService = true,
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 4, 12, 0, 0, DateTimeKind.Utc)
            });

        db.SaveChanges();
    }

    // Example posts to test with. Only used while developing, and only when there are no posts yet
    public static void AddExamplePosts(AppDbContext db)
    {
        if (db.Posts.Any()) return;

        db.Posts.AddRange(
            new Post
            {
                Title = "Controle isolatie huurwoningen",
                Slug = "controle-isolatie-huurwoningen",
                Summary = "Van indrukwekkende luchtbeelden van een bedrijfspand tot dynamische beelden van een bouwproject...",
                BodyMarkdown = "[Hier komt de tekst over dit project.]",
                Tags = "Thermografie, Huurwoningen",
                CoverImagePath = "/images/thermal-img.webp",
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 3, 12, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Title = "Videografie Opening Recyclingcentrum",
                Slug = "videografie-opening-recyclingcentrum",
                Summary = "Een locatie vanuit de lucht bekijken geeft vaak een compleet ander beeld dan fotografie vanaf de grond...",
                BodyMarkdown = "[Hier komt de tekst over dit project.]",
                Tags = "[Type], [Onderwerp]",
                CoverImagePath = "/images/milieustraat.jpeg",
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 2, 12, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Title = "Documentatie Bouwproject Zwembad",
                Slug = "documentatie-bouwproject-zwembad",
                Summary = "Sommige locaties zijn lastig, tijdrovend of risicovol om vanaf de grond te inspecteren...",
                BodyMarkdown = "[Hier komt de tekst over dit project.]",
                Tags = "[Type], [Onderwerp]",
                CoverImagePath = "/images/zwembad.jpeg",
                IsPublished = true,
                CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)
            },
            // This one tests formatting, a very long word, a missing summary and photo, and unsafe input
            new Post
            {
                Title = "Testbericht met een heel erg lange titel om te zien of de kaart en de pagina netjes blijven",
                Slug = "testbericht",
                BodyMarkdown = """
                    Dit is een **testbericht** met *opmaak* en een [link naar contact](/contact).

                    ## Een tussenkop

                    - Eerste punt
                    - Tweede punt

                    > Een citaat van een klant.

                    ![Warmtebeeld](/images/thermal-img.webp)

                    Een heel lang woord: Thermografischeisolatiecontrolewerkzaamhedenvoorhuurwoningencomplexenmetverduurzamingsopgave

                    Dit script mag niet werken: <script>alert('onveilig')</script>
                    """,
                IsPublished = true,
                CreatedAt = new DateTime(2025, 12, 31, 12, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Title = "Concept: dit mag niet op de site staan",
                Slug = "concept",
                BodyMarkdown = "Dit is een concept.",
                IsPublished = false
            });

        db.SaveChanges();
    }
}
