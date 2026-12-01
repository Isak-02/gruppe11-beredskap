using System.ComponentModel.DataAnnotations;
using gruppe11_beredskap.Models;

namespace gruppe11_beredskap.Tests;

public class AccountViewModelTests
{
    private static List<ValidationResult> Valider<T>(T model) where T : class
    {
        var feil = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), feil, validateAllProperties: true);
        return feil;
    }

    [Fact]
    public void LoggInn_GyldigModell_GirIngenFeil()
    {
        var model = new LoggInnViewModel { Epost = "ola@eksempel.no", Passord = "Passord123!" };

        Assert.Empty(Valider(model));
    }

    [Fact]
    public void LoggInn_ManglerPassord_GirFeilmelding()
    {
        var model = new LoggInnViewModel { Epost = "ola@eksempel.no" };

        var feil = Assert.Single(Valider(model));

        Assert.Contains("Passord", feil.MemberNames);
        Assert.Equal("Du må skrive inn passordet ditt", feil.ErrorMessage);
    }

    [Fact]
    public void GlemtPassord_UgyldigEpost_GirFeilmelding()
    {
        var model = new GlemtPassordViewModel { Epost = "ikke-en-epost" };

        var feil = Assert.Single(Valider(model));

        Assert.Contains("Epost", feil.MemberNames);
        Assert.Equal("E-postadressen er ikke gyldig", feil.ErrorMessage);
    }

    [Fact]
    public void TilbakestillPassord_UlikePassord_GirFeilmelding()
    {
        var model = new TilbakestillPassordViewModel
        {
            Epost = "ola@eksempel.no",
            Kode = "gyldig-kode",
            Passord = "Passord123!",
            BekreftPassord = "AnnetPassord123!"
        };

        var feil = Assert.Single(Valider(model));

        Assert.Contains("BekreftPassord", feil.MemberNames);
        Assert.Equal("Passordene er ikke like", feil.ErrorMessage);
    }

    [Fact]
    public void TilbakestillPassord_ManglerKode_GirFeilmelding()
    {
        var model = new TilbakestillPassordViewModel
        {
            Epost = "ola@eksempel.no",
            Kode = string.Empty,
            Passord = "Passord123!",
            BekreftPassord = "Passord123!"
        };

        var feil = Assert.Single(Valider(model));

        Assert.Contains("Kode", feil.MemberNames);
    }
}
