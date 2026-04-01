using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko} | {s.Miasto}");
    }

    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Email);
    }

    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko}");
    }

    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(p => p.Kategoria == "Analytics");

        return przedmiot != null
            ? new[] { $"{przedmiot.Nazwa} | start: {przedmiot.DataStartu:yyyy-MM-dd}" }
            : new[] { "Brak przedmiotów w kategorii Analytics" };
    }

    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        bool istnieje = DaneUczelni.Zapisy
            .Any(z => !z.CzyAktywny);

        return new[] { $"Czy istnieje nieaktywny zapis: {istnieje}" };
    }

    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        bool wszyscy = DaneUczelni.Prowadzacy
            .All(p => !string.IsNullOrWhiteSpace(p.Katedra));

        return new[] { $"Czy wszyscy mają katedrę: {wszyscy}" };
    }

    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        int liczba = DaneUczelni.Zapisy
            .Count(z => z.CzyAktywny);

        return new[] { $"Liczba aktywnych zapisów: {liczba}" };
    }

    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(m => m);
    }

    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(z => z.DataZapisu)
            .Take(3)
            .Select(z => $"{z.DataZapisu:yyyy-MM-dd} | StudentId: {z.StudentId} | PrzedmiotId: {z.PrzedmiotId}");
    }

    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return DaneUczelni.Przedmioty
            .OrderBy(p => p.Nazwa)
            .Skip(2)
            .Take(2)
            .Select(p => $"{p.Nazwa} | {p.Kategoria}");
    }

    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy,
                s => s.Id,
                z => z.StudentId,
                (s, z) => $"{s.Imie} {s.Nazwisko} | {z.DataZapisu:yyyy-MM-dd}");
    }

    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Studenci,
                z => z.StudentId,
                s => s.Id,
                (z, s) => new { z, s })
            .Join(DaneUczelni.Przedmioty,
                zs => zs.z.PrzedmiotId,
                p => p.Id,
                (zs, p) => $"{zs.s.Imie} {zs.s.Nazwisko} | {p.Nazwa}");
    }

    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Przedmioty,
                z => z.PrzedmiotId,
                p => p.Id,
                (z, p) => p.Nazwa)
            .GroupBy(n => n)
            .Select(g => $"{g.Key} | {g.Count()} zapisów");
    }

    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa != null)
            .Join(DaneUczelni.Przedmioty,
                z => z.PrzedmiotId,
                p => p.Id,
                (z, p) => new { p.Nazwa, z.OcenaKoncowa })
            .GroupBy(x => x.Nazwa)
            .Select(g => $"{g.Key} | średnia: {g.Average(x => x.OcenaKoncowa)}");
    }

    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, przedmioty) => $"{pr.Imie} {pr.Nazwisko} | {przedmioty.Count()} przedmiotów");
    }

    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa != null)
            .Join(DaneUczelni.Studenci,
                z => z.StudentId,
                s => s.Id,
                (z, s) => new { s, z.OcenaKoncowa })
            .GroupBy(x => x.s)
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko} | max: {g.Max(x => x.OcenaKoncowa)}");
    }

    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.CzyAktywny)
            .GroupBy(z => z.StudentId)
            .Where(g => g.Count() > 1)
            .Join(DaneUczelni.Studenci,
                g => g.Key,
                s => s.Id,
                (g, s) => $"{s.Imie} {s.Nazwisko} | {g.Count()} aktywne");
    }

    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(p => p.DataStartu.Month == 4 && p.DataStartu.Year == 2026)
            .Where(p => !DaneUczelni.Zapisy
                .Any(z => z.PrzedmiotId == p.Id && z.OcenaKoncowa != null))
            .Select(p => p.Nazwa);
    }

    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, przedmioty) => new { pr, przedmioty })
            .SelectMany(x => x.przedmioty.DefaultIfEmpty(),
                (x, p) => new { x.pr, p })
            .GroupJoin(DaneUczelni.Zapisy,
                x => x.p?.Id,
                z => z.PrzedmiotId,
                (x, zapisy) => new { x.pr, zapisy })
            .SelectMany(x => x.zapisy.DefaultIfEmpty(),
                (x, z) => new { x.pr, z })
            .Where(x => x.z?.OcenaKoncowa != null)
            .GroupBy(x => x.pr)
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko} | średnia: {g.Average(x => x.z!.OcenaKoncowa)}");
    }

    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.CzyAktywny)
            .Join(DaneUczelni.Studenci,
                z => z.StudentId,
                s => s.Id,
                (z, s) => s.Miasto)
            .GroupBy(m => m)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key} | {g.Count()} zapisów");
    }
}