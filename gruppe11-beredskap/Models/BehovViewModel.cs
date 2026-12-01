using System.ComponentModel.DataAnnotations;

namespace gruppe11_beredskap.Models;

// Skjemaet for å registrere et behov, med validering og feilmeldinger.
public class BehovViewModel

{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Du må velge type behov")]
    [Display(Name = "Type behov")]
    public string TypeBehov { get; set; }

    [Required(ErrorMessage = "Du må skrive en beskrivelse av behovet")]
    [StringLength(1000, ErrorMessage = "Beskrivelsen kan være maks 1000 tegn")]
    [Display(Name = "Beskrivelse")]
    public string Beskrivelse { get; set; }

    [Display(Name = "Geografisk område")]
    public string? GeografiskOmrade { get; set; }

    // Settes automatisk når behovet lagres. Vises i tabellen, fylles ikke inn i skjemaet.
    [Display(Name = "Opprettet")]
    public DateTime OpprettetTidspunkt { get; set; }

    [Required(ErrorMessage = "Du må velge prioritet")]
    [Display(Name = "Prioritet")]
    public string Prioritet { get; set; }

    // Fylles ut automatisk med navn, telefon og e-post til brukeren som er logget inn.
    // Skrives ikke inn i skjemaet, så det valideres ikke her.
    [Display(Name = "Kontaktpunkt")]
    public string? Kontaktpunkt { get; set; }

    public string Status { get; set; } = "Ny";

    [Required(ErrorMessage = "Du må tegne en markør eller sirkel på kartet for å velge sted")]
    public double? Latitude { get; set; }

    [Required(ErrorMessage = "Du må tegne en markør eller sirkel på kartet for å velge sted")]
    public double? Longitude { get; set; }

    // Valgfri. Settes bare når brukeren tegner en sirkel på kartet.
    // Maks 50 km, så ingen kan tegne en sirkel over store deler av landet
    [Range(1.0, 50000.0, ErrorMessage = "Radius må være mellom 1 og 50 000 meter")]
    [Display(Name = "Radius (meter)")]
    public double? Radius { get; set; }
}