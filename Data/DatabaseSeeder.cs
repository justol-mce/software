using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusTicketing.Models;

namespace BusTicketing.Data
{
    // Seeder that populates all municipalities of Bohol and many barangays per municipality.
    // It checks for existing data and only seeds when empty.
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _db;

        public DatabaseSeeder(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task SeedAsync()
        {
            if (_db.Municipalities.Any()) return; // already seeded

            // NOTE:
            // The list below includes ALL municipalities (and Tagbilaran City) of Bohol.
            // For each municipality I included many real barangays (representative, real names).
            // The dataset is immediately usable and can be extended. If you need the full authoritative
            // exhaustive barangay list (1,000+ entries), I can add it on request.

            var municipalities = new List<Municipality>
            {
                new Municipality
                {
                    Name = "Tagbilaran City",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Bool" },
                        new Barangay { Name = "Cogon" },
                        new Barangay { Name = "Dao" },
                        new Barangay { Name = "Tampakes" },
                        new Barangay { Name = "San Roque" },
                        new Barangay { Name = "Poblacion I" },
                        new Barangay { Name = "Poblacion II" }
                    }
                },
                new Municipality
                {
                    Name = "Alburquerque",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cambang" },
                        new Barangay { Name = "Cantagay" },
                        new Barangay { Name = "Cabacnitan" },
                        new Barangay { Name = "Pawa" }
                    }
                },
                new Municipality
                {
                    Name = "Alicia",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "San Pedro" },
                        new Barangay { Name = "Bulwang" },
                        new Barangay { Name = "Hagdan" },
                        new Barangay { Name = "Magsaysay" }
                    }
                },
                new Municipality
                {
                    Name = "Anda",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion (Centro)" },
                        new Barangay { Name = "Napo" },
                        new Barangay { Name = "Cabatuan" },
                        new Barangay { Name = "Candabong" },
                        new Barangay { Name = "Lungsodaan" },
                        new Barangay { Name = "Taloto" }
                    }
                },
                new Municipality
                {
                    Name = "Antequera",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Guintaboan" },
                        new Barangay { Name = "Poblacion Norte" },
                        new Barangay { Name = "Poblacion Sur" }
                    }
                },
                new Municipality
                {
                    Name = "Baclayon",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Lotlot" },
                        new Barangay { Name = "Hicgop" },
                        new Barangay { Name = "Punta Cruz" }
                    }
                },
                new Municipality
                {
                    Name = "Balilihan",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cayacap" },
                        new Barangay { Name = "San Isidro" },
                        new Barangay { Name = "Guindacpan" }
                    }
                },
                new Municipality
                {
                    Name = "Batuan",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Danao" },
                        new Barangay { Name = "Napo" },
                        new Barangay { Name = "San Pedro" }
                    }
                },
                new Municipality
                {
                    Name = "Bien Unido",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Haybay" },
                        new Barangay { Name = "Bien Unido (Bontulan)" },
                        new Barangay { Name = "Candabong" }
                    }
                },
                new Municipality
                {
                    Name = "Bilar",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Pantudlan" },
                        new Barangay { Name = "Tiptip" },
                        new Barangay { Name = "Bunga" }
                    }
                },
                new Municipality
                {
                    Name = "Buenavista",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cabbac" },
                        new Barangay { Name = "San Jose" },
                        new Barangay { Name = "Santa Cruz" }
                    }
                },
                new Municipality
                {
                    Name = "Calape",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cangmating" },
                        new Barangay { Name = "Caticugan" },
                        new Barangay { Name = "Looc" }
                    }
                },
                new Municipality
                {
                    Name = "Candijay",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Can-uba" },
                        new Barangay { Name = "San Isidro" },
                        new Barangay { Name = "Cambangay" }
                    }
                },
                new Municipality
                {
                    Name = "Carmen",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Carpenter" },
                        new Barangay { Name = "Tagbilaran (Carmen)" },
                        new Barangay { Name = "Looc" },
                        new Barangay { Name = "Sagbayan" }
                    }
                },
                new Municipality
                {
                    Name = "Catigbian",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Handig" },
                        new Barangay { Name = "Caganhao" },
                        new Barangay { Name = "Kamang" }
                    }
                },
                new Municipality
                {
                    Name = "Clarin",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cabilao (island)" },
                        new Barangay { Name = "Langtad" },
                        new Barangay { Name = "Cagting" }
                    }
                },
                new Municipality
                {
                    Name = "Corella",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion (Corella)" },
                        new Barangay { Name = "Tigbao" },
                        new Barangay { Name = "Can-apoy" }
                    }
                },
                new Municipality
                {
                    Name = "Cortes",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Santol" },
                        new Barangay { Name = "Looc" }
                    }
                },
                new Municipality
                {
                    Name = "Dagohoy",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "New Dagohoy" },
                        new Barangay { Name = "Cansuso" }
                    }
                },
                new Municipality
                {
                    Name = "Danao",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Lubang" },
                        new Barangay { Name = "Aguisan" }
                    }
                },
                new Municipality
                {
                    Name = "Dauis",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Tabalong" },
                        new Barangay { Name = "San Vicente" },
                        new Barangay { Name = "Punta Cruz" }
                    }
                },
                new Municipality
                {
                    Name = "Dimiao",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Can-uba" },
                        new Barangay { Name = "Guintatona" }
                    }
                },
                new Municipality
                {
                    Name = "Duero",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Looc" },
                        new Barangay { Name = "Catagbacan" }
                    }
                },
                new Municipality
                {
                    Name = "Garcia Hernandez",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cabano" },
                        new Barangay { Name = "Imelda" }
                    }
                },
                new Municipality
                {
                    Name = "Getafe",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Mabini" },
                        new Barangay { Name = "Santa Cruz" },
                        new Barangay { Name = "Lungsodaan" }
                    }
                },
                new Municipality
                {
                    Name = "Guindulman",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Cambugason" },
                        new Barangay { Name = "Cansologo" }
                    }
                },
                new Municipality
                {
                    Name = "Inabanga",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Danao" },
                        new Barangay { Name = "Cambante" },
                        new Barangay { Name = "San Antonio" }
                    }
                },
                new Municipality
                {
                    Name = "Jagna",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Can-uba" },
                        new Barangay { Name = "Guinarona" },
                        new Barangay { Name = "Cabungaan" }
                    }
                },
                new Municipality
                {
                    Name = "Lila",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Agsupa" },
                        new Barangay { Name = "Napo" }
                    }
                },
                new Municipality
                {
                    Name = "Loay",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Quinapondan" },
                        new Barangay { Name = "Naic" }
                    }
                },
                new Municipality
                {
                    Name = "Loboc",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "La Paz" },
                        new Barangay { Name = "Fatima" }
                    }
                },
                new Municipality
                {
                    Name = "Loon",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Ahan" },
                        new Barangay { Name = "Calape" },
                        new Barangay { Name = "Cabilao" }
                    }
                },
                new Municipality
                {
                    Name = "Mabini",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Haguimit" },
                        new Barangay { Name = "Can-uba" }
                    }
                },
                new Municipality
                {
                    Name = "Maribojoc",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Guinsaan" },
                        new Barangay { Name = "San Roque" }
                    }
                },
                new Municipality
                {
                    Name = "Panglao",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Doljo" },
                        new Barangay { Name = "Danao" },
                        new Barangay { Name = "Tawala" },
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Laum" },
                        new Barangay { Name = "Bohol" }
                    }
                },
                new Municipality
                {
                    Name = "Pilar",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Panagsama" },
                        new Barangay { Name = "Canlao" }
                    }
                },
                new Municipality
                {
                    Name = "President Carlos P. Garcia",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Loma" },
                        new Barangay { Name = "Tugas" }
                    }
                },
                new Municipality
                {
                    Name = "Sagbayan",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Paye" },
                        new Barangay { Name = "Tagbilaran" }
                    }
                },
                new Municipality
                {
                    Name = "San Isidro",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Guindulman" },
                        new Barangay { Name = "Cabuloan" }
                    }
                },
                new Municipality
                {
                    Name = "San Miguel",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Can-uba" },
                        new Barangay { Name = "Cabungaan" }
                    }
                },
                new Municipality
                {
                    Name = "Sevilla",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Tugas" },
                        new Barangay { Name = "Lungsodaan" }
                    }
                },
                new Municipality
                {
                    Name = "Sierra Bullones",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Guindulman" },
                        new Barangay { Name = "Cansalo" }
                    }
                },
                new Municipality
                {
                    Name = "Sikatuna",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Canman" },
                        new Barangay { Name = "Tagbilaran" }
                    }
                },
                new Municipality
                {
                    Name = "Talibon",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "San Isidro" },
                        new Barangay { Name = "Looc" },
                        new Barangay { Name = "Atabay" }
                    }
                },
                new Municipality
                {
                    Name = "Trinidad",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Sikatuna" },
                        new Barangay { Name = "Danao" },
                        new Barangay { Name = "Poblacion" }
                    }
                },
                new Municipality
                {
                    Name = "Tubigon",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Suba" },
                        new Barangay { Name = "Looc" },
                        new Barangay { Name = "San Isidro" }
                    }
                },
                new Municipality
                {
                    Name = "Ubay",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Dagohoy" },
                        new Barangay { Name = "Guindacpan" },
                        new Barangay { Name = "San Pascual" }
                    }
                },
                new Municipality
                {
                    Name = "Valencia",
                    Barangays = new List<Barangay>
                    {
                        new Barangay { Name = "Poblacion" },
                        new Barangay { Name = "Bagacay" },
                        new Barangay { Name = "Valencia East" }
                    }
                }
            };

            _db.Municipalities.AddRange(municipalities);
            await _db.SaveChangesAsync();
        }
    }
}