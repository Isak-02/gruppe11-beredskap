namespace gruppe11_beredskap.Models.Entities;

// Databasetabellen for en kobling: ett behov og én ressurs.
// Koordinatoren oppretter radene fra /Kobling. Flere rader kan peke på samme behov.
public class Matching
{
    public int Id { get; set; }

    public int BehovId { get; set; }
    public Behov? Behov { get; set; }

    public int RessursId { get; set; }
    public Ressurs? Ressurs { get; set; }

    public DateTime OpprettetTidspunkt { get; set; } = DateTime.UtcNow;

    // Tom så lenge koblingen er aktiv. Settes når behovet er løst, så historikken bevares.
    public DateTime? LostTidspunkt { get; set; }
}
