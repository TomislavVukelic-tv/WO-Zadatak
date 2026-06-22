using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WO_Zadatak.Data;
using WO_Zadatak.Utilities;

namespace WO_Zadatak.Controllers
{
    [Route("api/seed")]
    public sealed class SeedController : Controller
    {
        private const int TotalPartners = 5000;
        private const int BatchSize = 100;
        private const int RngSeed = 20081995;

        private readonly IPartnerRepository _partners;

        public SeedController(IPartnerRepository partners)
        {
            _partners = partners;
        }

        private readonly List<string> SeedFirstName = new()
        {
            "Luka", "Ivan", "Marko", "David", "Petar", "Filip", "Mateo", "Jakov", "Josip", "Karlo",
            "Borna", "Fran", "Ante", "Leon", "Noa", "Marin", "Mihael", "Dominik", "Niko", "Roko",
            "Lovro", "Tomislav", "Stjepan", "Mario", "Kristijan", "Daniel", "Dino", "Edi", "Goran", "Igor",
            "Matija", "Nikola", "Robert", "Silvio", "Zvonimir", "Bruno", "Antonio", "Alen", "Damir", "Denis",
            "Mia", "Lucija", "Sara", "Ana", "Ema", "Petra", "Lana", "Nika", "Marta", "Elena",
            "Rita", "Marija", "Eva", "Iva", "Tea", "Lara", "Ivona", "Hana", "Leona", "Dora",
            "Klara", "Maja", "Nina", "Branka", "Ivana", "Katarina", "Kristina", "Martina", "Jelena", "Marina",
            "Anamarija", "Barbara", "Valentina", "Veronika", "Monika", "Gabrijela", "Andrea", "Antonija", "Danijela", "Dragica",
            "Mirjana", "Snježana", "Vesna", "Dubravka", "Sanja", "Tatjana", "Zorica", "Biserka", "Gordana", "Jadranka",
            "Ljiljana", "Nada", "Ružica", "Branko", "Darko", "Dražen", "Milan", "Vlado", "Zdravko", "Željko"
        };
        private readonly List<string> SeedLastName = new()
        {
            "Horvat", "Kovačević", "Babić", "Marić", "Jurić", "Novak", "Kovačić", "Knežević", "Vuković", "Marković",
            "Matić", "Petrović", "Tomat", "Kolić", "Pavlović", "Blažević", "Božić", "Lovrić", "Pavić", "Radić",
            "Perić", "Franjić", "Galić", "Antunović", "Barišić", "Čolina", "Kralj", "Lončar", "Filipović", "Abramović",
            "Posavec", "Herceg", "Koren", "Šimunić", "Vlahović", "Vidović", "Tomić", "Popović", "Grgić", "Jukić",
            "Lukić", "Katanec", "Jurković", "Martinović", "Zebić", "Kosić", "Modrić", "Mandić", "Kovačićek", "Belan",
            "Štimac", "Jerković", "Bašić", "Golub", "Turk", "Poljak", "Mikulić", "Begić", "Zorić", "Crnković",
            "Kranjčar", "Pintar", "Šarić", "Varga", "Sertić", "Boras", "Vučković", "Klarić", "Rupčić", "Kolarić",
            "Sever", "Jurčević", "Kovač", "Milković", "Dukić", "Barić", "Jakovljević", "Ostojić", "Stanić", "Brkljačić",
            "Rajić", "Karamarko", "Bilandžija", "Šimić", "Brdar", "Mamić", "Kelava", "Knez", "Belošević", "Boban",
            "Zovko", "Šunjić", "Radoš", "Sučić", "Abramušić", "Pende", "Šokčević", "Koprić", "Kurevija", "Gelo"
        };
        private readonly List<string> SeedStreet = new()
        {
            "Ilica", "Vlaška ulica", "Maksimirska cesta", "Savska cesta", "Slavonska avenija", "Zagrebačka avenija", "Ulica grada Vukovara", "Ulica kralja Zvonimira", "Ulica kneza Branimira", "Ulica Ivana Tkalčića",
            "Radićeva ulica", "Gundulićeva ulica", "Preradovićeva ulica", "Frankopanska ulica", "Mesnička ulica", "Ulica Nikole Tesle", "Gajeva ulica", "Amruševa ulica", "Petrinjska ulica", "Palmotićeva ulica",
            "Draškovićeva ulica", "Jurišićeva ulica", "Bogovićeva ulica", "Margaretska ulica", "Varšavska ulica", "Dalmatinska ulica", "Medulićeva ulica", "Kačićeva ulica", "Klaićeva ulica", "Ulica Vjekoslava Klaića",
            "Deželićeva ulica", "Vodnikova ulica", "Mihanovićeva ulica", "Miramarska cesta", "Trnjanska cesta", "Radnička cesta", "Heinzelova ulica", "Šubićeva ulica", "Držićeva avenija", "Ulica grada Gospića",
            "Selska cesta", "Zagrebačka cesta", "Rudeška cesta", "Horvaćanska cesta", "Ljubljanska avenija", "Aleja Bologne", "Ozaljska ulica", "Trakošćanska ulica", "Krapinska ulica", "Baštijanova ulica",
            "Nova ves", "Jurjevska ulica", "Tuškanac", "Pantovčak", "Zelengaj", "Mlinovi", "Gračanska cesta", "Bukovačka cesta", "Ulica kralja Tomislava", "Marmontova ulica",
            "Stradun", "Kalelarga", "Korzo", "Poljička cesta", "Ulica Domovinskog rata", "Velebitska ulica", "Zvonimirova ulica", "Ulica Ruđera Boškovića", "Dubrovačka ulica", "Splitska ulica",
            "Osječka ulica", "Riječka ulica", "Šibenska ulica", "Zadarska ulica", "Karlovačka cesta", "Varaždinska ulica", "Bjelovarska ulica", "Vinkovačka ulica", "Vukovarska ulica", "Istarska ulica",
            "Kvarnerska ulica", "Opatijska ulica", "Trg bana Josipa Jelačića", "Trg žrtava fašizma", "Trg Francuske republike", "Trg kralja Tomislava", "Trg Stjepana Radića", "Britanski trg", "Kvaternikov trg", "Obala kneza Branimira",
            "Zagrebačka ulica", "Ulica Antuna Gustava Matoša", "Ulica Vladimira Nazora", "Ulica Tina Ujevića", "Ulica Miroslava Krleže", "Ulica Ivane Brlić-Mažuranić", "Ulica Augusta Šenoe", "Ulica Stjepana Radića", "Aleja pomoraca", "Zadnja ulica"
        };
        private readonly List<string> SeedCity = new()
        {
            "Zagreb", "Split", "Rijeka", "Osijek", "Zadar", "Velika Gorica", "Slavonski Brod", "Pula", "Karlovac", "Sisak",
            "Varaždin", "Šibenik", "Dubrovnik", "Bjelovar", "Koprivnica", "Vinkovci", "Vukovar", "Zaprešić", "Đakovo", "Čakovec",
            "Požega", "Sinj", "Petrinja", "Kutina", "Virovitica", "Križevci", "Samobor", "Dugo Selo", "Metković", "Vrbovec",
            "Daruvar", "Vodice", "Makarska", "Rovinj", "Trogir", "Poreč", "Županja", "Kastav", "Nova Gradiška", "Opatija",
            "Labin", "Omiš", "Ivanić-Grad", "Biograd na Moru", "Crikvenica", "Novi Marof", "Slatina", "Krapina", "Pazin", "Ilok",
            "Senj", "Mali Lošinj", "Knin", "Ogulin", "Našice", "Novska", "Gospić", "Duga Resa", "Imotski", "Belišće",
            "Donji Miholjac", "Beli Manastir", "Pakrac", "Ludbreg", "Trilj", "Valpovo", "Buzet", "Pregrada", "Pleternica", "Otočac",
            "Hvar", "Supetar", "Korčula", "Vis", "Komiža", "Cres", "Krk", "Rab", "Pag", "Novigrad",
            "Umag", "Vodnjan", "Buje", "Orahovica", "Grubišno Polje", "Čazma", "Garešnica", "Lipik", "Hrvatska Kostajnica", "Slunj",
            "Ozalj", "Delnice", "Čabar", "Vrbovsko", "Kraljevica", "Bakar", "Novi Vinodolski", "Skradin", "Drniš", "Vrgorac"
        };

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var rng = new LCG(RngSeed);

            string numberPrefix = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            string runId = (DateTime.UtcNow.Ticks % 1_000_000).ToString("D6");

            var partnerBatch = NewPartnerTable();
            var policyBatch = NewPolicyTable();
            var batchPartnerNumbers = new List<string>(BatchSize);

            for (int i = 0; i < TotalPartners; i++)
            {
                int batchIndex = batchPartnerNumbers.Count;

                int typeId = rng.RangeInt(1, 2);
                bool isForeign = rng.RangeInt(0, 1) == 1;
                string firstName = SeedFirstName[rng.RangeInt(0, SeedFirstName.Count - 1)];
                string lastName = SeedLastName[rng.RangeInt(0, SeedLastName.Count - 1)];
                string gender = typeId == 2 ? "N" : (rng.RangeInt(0, 1) == 0 ? "M" : "F");
                string partnerNumber = numberPrefix + i.ToString("D6");
                string externalCode = "EXT" + runId + i.ToString("D7");
                string? pin = (isForeign && rng.RangeInt(0, 1) == 0) ? null : GeneratePin(rng);
                string address = BuildAddress(rng);

                var pr = partnerBatch.NewRow();
                pr["FirstName"] = firstName;
                pr["LastName"] = lastName;
                pr["Address"] = (object?)address ?? DBNull.Value;
                pr["PartnerNumber"] = partnerNumber;
                pr["CroatianPIN"] = (object?)pin ?? DBNull.Value;
                pr["PartnerTypeId"] = typeId;
                pr["CreatedByUser"] = "seed";
                pr["IsForeign"] = isForeign;
                pr["ExternalCode"] = externalCode;
                pr["Gender"] = gender;
                partnerBatch.Rows.Add(pr);
                batchPartnerNumbers.Add(partnerNumber);

                int policyCount = rng.RangeInt(1, 8);
                for (int p = 0; p < policyCount; p++)
                {
                    var por = policyBatch.NewRow();
                    por["PartnerId"] = batchIndex;
                    por["PolicyNumber"] = GeneratePolicyNumber(rng);
                    por["Amount"] = GenerateAmount(rng);
                    policyBatch.Rows.Add(por);
                }

                bool isLast = i == TotalPartners - 1;
                if (batchPartnerNumbers.Count == BatchSize || isLast)
                {
                    await FlushBatchAsync(partnerBatch, policyBatch, batchPartnerNumbers, cancellationToken);

                    partnerBatch = NewPartnerTable();
                    policyBatch = NewPolicyTable();
                    batchPartnerNumbers.Clear();
                }
            }

            return Redirect("/");
        }

        private async Task FlushBatchAsync(
            DataTable partnerBatch,
            DataTable policyBatch,
            List<string> batchPartnerNumbers,
            CancellationToken cancellationToken)
        {
            var idMap = await _partners.BulkInsertPartnersAsync(partnerBatch, cancellationToken);

            var realIds = new int[batchPartnerNumbers.Count];
            for (int b = 0; b < batchPartnerNumbers.Count; b++)
            {
                realIds[b] = idMap[batchPartnerNumbers[b]];
            }

            foreach (DataRow por in policyBatch.Rows)
            {
                int index = (int)por["PartnerId"];
                por["PartnerId"] = realIds[index];
            }

            await _partners.BulkInsertPoliciesAsync(policyBatch, cancellationToken);
        }

        private static DataTable NewPartnerTable()
        {
            var table = new DataTable();
            table.Columns.Add("FirstName", typeof(string));
            table.Columns.Add("LastName", typeof(string));
            table.Columns.Add("Address", typeof(string));
            table.Columns.Add("PartnerNumber", typeof(string));
            table.Columns.Add("CroatianPIN", typeof(string));
            table.Columns.Add("PartnerTypeId", typeof(int));
            table.Columns.Add("CreatedByUser", typeof(string));
            table.Columns.Add("IsForeign", typeof(bool));
            table.Columns.Add("ExternalCode", typeof(string));
            table.Columns.Add("Gender", typeof(string));
            return table;
        }

        private static DataTable NewPolicyTable()
        {
            var table = new DataTable();
            table.Columns.Add("PartnerId", typeof(int));
            table.Columns.Add("PolicyNumber", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            return table;
        }

        private string BuildAddress(LCG rng)
        {
            string street = SeedStreet[rng.RangeInt(0, SeedStreet.Count - 1)];
            int houseNo = rng.RangeInt(1, 200);
            string city = SeedCity[rng.RangeInt(0, SeedCity.Count - 1)];
            int postalCode = rng.RangeInt(10000, 53299);
            return $"{street} {houseNo}, {postalCode} {city}";
        }

        private static string GeneratePin(LCG rng)
        {
            var digits = new char[11];
            for (int i = 0; i < digits.Length; i++)
            {
                digits[i] = (char)('0' + rng.RangeInt(0, 9));
            }
            return new string(digits);
        }

        private static string GeneratePolicyNumber(LCG rng)
        {
            var digits = new char[13];
            for (int i = 0; i < digits.Length; i++)
            {
                digits[i] = (char)('0' + rng.RangeInt(0, 9));
            }
            return new string(digits);
        }

        private static decimal GenerateAmount(LCG rng)
        {
            int whole = rng.RangeInt(50, 3000);
            int cents = rng.RangeInt(0, 99);
            return whole + (cents / 100m);
        }
    }
}
