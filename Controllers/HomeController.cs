using Microsoft.AspNetCore.Mvc;
using TAREA4.Models;

namespace TAREA4.Controllers;

public class HomeController : Controller
{
    private List<Raza> _razas;

    public HomeController()
    {
        _razas = GenerarRazasDePerros();
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult ObtenerRazas(int pagina = 1, int tamanoPagina = 6)
    {
        var razasPagina = _razas.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();
        var totalRazas = _razas.Count;
        var totalPaginas = (int)Math.Ceiling((double)totalRazas / tamanoPagina);

        return Json(new ListaRazas
        {
            Razas = razasPagina,
            PaginaActual = pagina,
            TotalPaginas = totalPaginas,
            TotalRazas = totalRazas
        });
    }

    private List<Raza> GenerarRazasDePerros()
    {
        return new List<Raza>
        {
            new Raza 
            {
                Id = 1,
                Nombre = "Labrador Retriever",
                Peso = "25-36 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Canadá",
                Caracteristicas = "Amigable, activo y extrovertido",
                Imagen = "/images/perros/labrador.png"
            },
            new Raza 
            {
                Id = 2,
                Nombre = "Bulldog Francés",
                Peso = "8-14 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "10-12 años",
                Origen = "Francia",
                Caracteristicas = "Cariñoso, juguetón y tranquilo",
                Imagen = "/images/perros/french-bulldog.png"
            },
            new Raza 
            {
                Id = 3,
                Nombre = "Golden Retriever",
                Peso = "25-34 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Reino Unido",
                Caracteristicas = "Inteligente, amigable y devoto",
                Imagen = "/images/perros/golden.png"
            },
            new Raza 
            {
                Id = 4,
                Nombre = "Pastor Alemán",
                Peso = "22-40 kg",
                Tamaño = "Grande",
                EsperanzaVida = "9-13 años",
                Origen = "Alemania",
                Caracteristicas = "Confiado, valiente e inteligente",
                Imagen = "/images/perros/german-shepherd.png"
            },
            new Raza 
            {
                Id = 5,
                Nombre = "Poodle",
                Peso = "4-30 kg (varía por tamaño)",
                Tamaño = "Variado",
                EsperanzaVida = "10-18 años",
                Origen = "Alemania/Francia",
                Caracteristicas = "Inteligente, activo y alerta",
                Imagen = "/images/perros/poodle.png"
            },
            new Raza 
            {
                Id = 6,
                Nombre = "Beagle",
                Peso = "9-11 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Amigable, curioso y alegre",
                Imagen = "/images/perros/beagle.png"
            },
            new Raza 
            {
                Id = 7,
                Nombre = "Rottweiler",
                Peso = "36-61 kg",
                Tamaño = "Grande",
                EsperanzaVida = "8-10 años",
                Origen = "Alemania",
                Caracteristicas = "Leal, seguro y valiente",
                Imagen = "/images/perros/rottweiler.png"
            },
            new Raza 
            {
                Id = 8,
                Nombre = "Yorkshire Terrier",
                Peso = "2-3 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "13-16 años",
                Origen = "Reino Unido",
                Caracteristicas = "Energético, afectuoso y valiente",
                Imagen = "/images/perros/yorkshire.png"
            },
            new Raza 
            {
                Id = 9,
                Nombre = "Boxer",
                Peso = "25-32 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Alemania",
                Caracteristicas = "Juguetón, energético y leal",
                Imagen = "/images/perros/boxer.png"
            },
            new Raza 
            {
                Id = 10,
                Nombre = "Dachshund",
                Peso = "7-14 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-16 años",
                Origen = "Alemania",
                Caracteristicas = "Valiente, curioso y divertido",
                Imagen = "/images/perros/dachshund.png"
            },
            new Raza 
            {
                Id = 11,
                Nombre = "Siberian Husky",
                Peso = "16-27 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "Rusia",
                Caracteristicas = "Amistoso, enérgico y alerta",
                Imagen = "/images/perros/husky.png"
            },
            new Raza 
            {
                Id = 12,
                Nombre = "Doberman",
                Peso = "32-45 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Alemania",
                Caracteristicas = "Inteligente, leal y protector",
                Imagen = "/images/perros/doberman.png"
            },
            new Raza 
            {
                Id = 13,
                Nombre = "Shih Tzu",
                Peso = "4-7 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "10-18 años",
                Origen = "China",
                Caracteristicas = "Cariñoso, alegre y amigable",
                Imagen = "/images/perros/shih-tzu.png"
            },
            new Raza 
            {
                Id = 14,
                Nombre = "Chihuahua",
                Peso = "1-3 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "14-16 años",
                Origen = "México",
                Caracteristicas = "Valiente, vivaz y alerta",
                Imagen = "/images/perros/chihuahua.png"
            },
            new Raza 
            {
                Id = 15,
                Nombre = "Pomeranian",
                Peso = "1-3 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-16 años",
                Origen = "Polonia/Alemania",
                Caracteristicas = "Extrovertido, inteligente y vivaz",
                Imagen = "/images/perros/pomeranian.png"
            },
            new Raza 
            {
                Id = 16,
                Nombre = "Corgi",
                Peso = "11-14 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Inteligente, alerta y afectuoso",
                Imagen = "/images/perros/corgi.png"
            },
            new Raza 
            {
                Id = 17,
                Nombre = "Gran Danés",
                Peso = "50-82 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "7-10 años",
                Origen = "Alemania",
                Caracteristicas = "Amable, cariñoso y paciente",
                Imagen = "/images/perros/great-dane.png"
            },
            new Raza 
            {
                Id = 18,
                Nombre = "Border Collie",
                Peso = "14-20 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Inteligente, enérgico y trabajador",
                Imagen = "/images/perros/border-collie.png"
            },
            new Raza 
            {
                Id = 19,
                Nombre = "Bichón Frisé",
                Peso = "5-10 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "España",
                Caracteristicas = "Juguetón, curioso y afectuoso",
                Imagen = "/images/perros/bichon.png"
            },
            new Raza 
            {
                Id = 20,
                Nombre = "Maltés",
                Peso = "2-4 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Malta",
                Caracteristicas = "Gentil, juguetón y afectuoso",
                Imagen = "/images/perros/maltese.png"
            },
            new Raza 
            {
                Id = 21,
                Nombre = "Pug",
                Peso = "6-8 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "China",
                Caracteristicas = "Cariñoso, juguetón y tranquilo",
                Imagen = "/images/perros/pug.png"
            },
            new Raza 
            {
                Id = 22,
                Nombre = "Boston Terrier",
                Peso = "5-11 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "11-13 años",
                Origen = "Estados Unidos",
                Caracteristicas = "Amigable, brillante y divertido",
                Imagen = "/images/perros/boston-terrier.png"
            },
            new Raza 
            {
                Id = 23,
                Nombre = "Cavalier King Charles Spaniel",
                Peso = "5-8 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "9-14 años",
                Origen = "Reino Unido",
                Caracteristicas = "Afectuoso, gentil y adaptable",
                Imagen = "/images/perros/cavalier.png"
            },
            new Raza 
            {
                Id = 24,
                Nombre = "Schnauzer Miniatura",
                Peso = "5-7 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Alemania",
                Caracteristicas = "Inteligente, alerta y cariñoso",
                Imagen = "/images/perros/schnauzer-miniatura.png"
            },
            new Raza 
            {
                Id = 25,
                Nombre = "West Highland White Terrier",
                Peso = "7-10 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-16 años",
                Origen = "Escocia",
                Caracteristicas = "Valiente, alegre y leal",
                Imagen = "/images/perros/westie.png"
            },
            new Raza 
            {
                Id = 26,
                Nombre = "Scottish Terrier",
                Peso = "8-10 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "11-13 años",
                Origen = "Escocia",
                Caracteristicas = "Independiente, inteligente y valiente",
                Imagen = "/images/perros/scottish-terrier.png"
            },
            new Raza 
            {
                Id = 27,
                Nombre = "Fox Terrier",
                Peso = "7-8 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Energético, audaz y amigable",
                Imagen = "/images/perros/fox-terrier.png"
            },
            new Raza 
            {
                Id = 28,
                Nombre = "Jack Russell Terrier",
                Peso = "6-8 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "13-16 años",
                Origen = "Reino Unido",
                Caracteristicas = "Energético, inteligente y valiente",
                Imagen = "/images/perros/jack-russell.png"
            },
            new Raza 
            {
                Id = 29,
                Nombre = "Chihuahua de Pelo Largo",
                Peso = "1-3 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "14-16 años",
                Origen = "México",
                Caracteristicas = "Audaz, vivaz y afectuoso",
                Imagen = "/images/perros/chihuahua-pelo-largo.png"
            },
            new Raza 
            {
                Id = 30,
                Nombre = "Pekinés",
                Peso = "3-6 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-14 años",
                Origen = "China",
                Caracteristicas = "Noble, leal y afectuoso",
                Imagen = "/images/perros/pequines.png"
            },
            new Raza 
            {
                Id = 31,
                Nombre = "Shiba Inu",
                Peso = "8-11 kg",
                Tamaño = "Pequeño-Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Japón",
                Caracteristicas = "Alerto, confiado y valiente",
                Imagen = "/images/perros/shiba-inu.png"
            },
            new Raza 
            {
                Id = 32,
                Nombre = "Basenji",
                Peso = "9-11 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-16 años",
                Origen = "África Central",
                Caracteristicas = "Inteligente, independiente y curioso",
                Imagen = "/images/perros/basenji.png"
            },
            new Raza 
            {
                Id = 33,
                Nombre = "Papillón",
                Peso = "3-5 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "13-16 años",
                Origen = "Francia",
                Caracteristicas = "Amigable, enérgico y alerta",
                Imagen = "/images/perros/papillon.png"
            },
            new Raza 
            {
                Id = 34,
                Nombre = "Brussels Griffon",
                Peso = "3-6 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Bélgica",
                Caracteristicas = "Sensible, curioso y alerta",
                Imagen = "/images/perros/brussels-griffon.png"
            },
            new Raza 
            {
                Id = 35,
                Nombre = "Cairn Terrier",
                Peso = "6-7 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Escocia",
                Caracteristicas = "Alegre, alerta y valiente",
                Imagen = "/images/perros/cairn-terrier.png"
            },
            new Raza 
            {
                Id = 36,
                Nombre = "Dachshund Miniatura",
                Peso = "4-5 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-16 años",
                Origen = "Alemania",
                Caracteristicas = "Valiente, curioso y divertido",
                Imagen = "/images/perros/dachshund-miniatura.png"
            },
            new Raza 
            {
                Id = 37,
                Nombre = "Italian Greyhound",
                Peso = "3-5 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Italia",
                Caracteristicas = "Cariñoso, juguetón y sensible",
                Imagen = "/images/perros/italian-greyhound.png"
            },
            new Raza 
            {
                Id = 38,
                Nombre = "Lhasa Apso",
                Peso = "5-8 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-14 años",
                Origen = "Tíbet",
                Caracteristicas = "Inteligente, confiado y alerta",
                Imagen = "/images/perros/lhasa-apso.png"
            },
            new Raza 
            {
                Id = 39,
                Nombre = "Manchester Terrier",
                Peso = "5-10 kg",
                Tamaño = "Pequeño-Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "Reino Unido",
                Caracteristicas = "Ágil, alerta y leal",
                Imagen = "/images/perros/manchester-terrier.png"
            },
            new Raza 
            {
                Id = 40,
                Nombre = "Norfolk Terrier",
                Peso = "5-6 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Alegre, valiente y cariñoso",
                Imagen = "/images/perros/norfolk-terrier.png"
            },
            new Raza 
            {
                Id = 41,
                Nombre = "Bulldog Inglés",
                Peso = "18-25 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "8-10 años",
                Origen = "Reino Unido",
                Caracteristicas = "Valiente, digno y tranquilo",
                Imagen = "/images/perros/bulldog-ingles.png"
            },
            new Raza 
            {
                Id = 42,
                Nombre = "Cocker Spaniel",
                Peso = "12-15 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Alegre, cariñoso y juguetón",
                Imagen = "/images/perros/cocker-spaniel.png"
            },
            new Raza 
            {
                Id = 43,
                Nombre = "Basset Hound",
                Peso = "20-29 kg",
                Tamaño = "Mediano-Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Francia",
                Caracteristicas = "Paciente, tranquilo y testarudo",
                Imagen = "/images/perros/basset-hound.png"
            },
            new Raza 
            {
                Id = 44,
                Nombre = "Bull Terrier",
                Peso = "22-38 kg",
                Tamaño = "Mediano-Grande",
                EsperanzaVida = "10-14 años",
                Origen = "Reino Unido",
                Caracteristicas = "Travieso, valiente y leal",
                Imagen = "/images/perros/bull-terrier.png"
            },
            new Raza 
            {
                Id = 45,
                Nombre = "Shar Pei",
                Peso = "18-29 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "8-10 años",
                Origen = "China",
                Caracteristicas = "Noble, reservado y leal",
                Imagen = "/images/perros/shar-pei.png"
            },
            new Raza 
            {
                Id = 46,
                Nombre = "Welsh Corgi Pembroke",
                Peso = "11-14 kg",
                Tamaño = "Pequeño-Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Gales",
                Caracteristicas = "Inteligente, alerta y afectuoso",
                Imagen = "/images/perros/corgi-pembroke.png"
            },
            new Raza 
            {
                Id = 47,
                Nombre = "Shetland Sheepdog",
                Peso = "6-12 kg",
                Tamaño = "Pequeño-Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "Escocia",
                Caracteristicas = "Inteligente, trabajador y dulce",
                Imagen = "/images/perros/shetland-sheepdog.png"
            },
            new Raza 
            {
                Id = 48,
                Nombre = "Australian Cattle Dog",
                Peso = "15-22 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-16 años",
                Origen = "Australia",
                Caracteristicas = "Energético, inteligente y leal",
                Imagen = "/images/perros/australian-cattle.png"
            },
            new Raza 
            {
                Id = 49,
                Nombre = "Border Terrier",
                Peso = "5-7 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Afectuoso, alerta y valiente",
                Imagen = "/images/perros/border-terrier.png"
            },
            new Raza 
            {
                Id = 50,
                Nombre = "Bullmastiff",
                Peso = "45-59 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "7-9 años",
                Origen = "Reino Unido",
                Caracteristicas = "Protector, confiable y valiente",
                Imagen = "/images/perros/bullmastiff.png"
            },
            new Raza 
            {
                Id = 51,
                Nombre = "Chow Chow",
                Peso = "20-32 kg",
                Tamaño = "Mediano-Grande",
                EsperanzaVida = "9-12 años",
                Origen = "China",
                Caracteristicas = "Digno, leal y reservado",
                Imagen = "/images/perros/chow-chow.png"
            },
            new Raza 
            {
                Id = 52,
                Nombre = "Dalmatian",
                Peso = "20-32 kg",
                Tamaño = "Mediano-Grande",
                EsperanzaVida = "10-13 años",
                Origen = "Croacia",
                Caracteristicas = "Energético, juguetón y sensible",
                Imagen = "/images/perros/dalmatian.png"
            },
            new Raza 
            {
                Id = 53,
                Nombre = "English Springer Spaniel",
                Peso = "18-25 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "Reino Unido",
                Caracteristicas = "Alegre, activo y amigable",
                Imagen = "/images/perros/springer-spaniel.png"
            },
            new Raza 
            {
                Id = 54,
                Nombre = "Finnish Spitz",
                Peso = "12-16 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Finlandia",
                Caracteristicas = "Vivaz, amigable y alerta",
                Imagen = "/images/perros/finnish-spitz.png"
            },
            new Raza 
            {
                Id = 55,
                Nombre = "Irish Terrier",
                Peso = "11-12 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "13-15 años",
                Origen = "Irlanda",
                Caracteristicas = "Audaz, vivaz y protector",
                Imagen = "/images/perros/irish-terrier.png"
            },
            new Raza 
            {
                Id = 56,
                Nombre = "Keeshond",
                Peso = "16-18 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Holanda",
                Caracteristicas = "Amigable, alerta y juguetón",
                Imagen = "/images/perros/keeshond.png"
            },
            new Raza 
            {
                Id = 57,
                Nombre = "Norwegian Elkhound",
                Peso = "20-24 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-15 años",
                Origen = "Noruega",
                Caracteristicas = "Valiente, leal y amigable",
                Imagen = "/images/perros/norwegian-elkhound.png"
            },
            new Raza 
            {
                Id = 58,
                Nombre = "Portuguese Water Dog",
                Peso = "16-27 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "11-13 años",
                Origen = "Portugal",
                Caracteristicas = "Energético, inteligente y aventurero",
                Imagen = "/images/perros/portuguese-water.png"
            },
            new Raza 
            {
                Id = 59,
                Nombre = "Samoyedo",
                Peso = "20-30 kg",
                Tamaño = "Mediano-Grande",
                EsperanzaVida = "12-14 años",
                Origen = "Rusia",
                Caracteristicas = "Amigable, adaptable y juguetón",
                Imagen = "/images/perros/samoyedo.png"
            },
            new Raza 
            {
                Id = 60,
                Nombre = "Schipperke",
                Peso = "4-7 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "13-15 años",
                Origen = "Bélgica",
                Caracteristicas = "Curioso, alerta y confiado",
                Imagen = "/images/perros/schipperke.png"
            },
            new Raza 
            {
                Id = 61,
                Nombre = "Akita Inu",
                Peso = "32-45 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Japón",
                Caracteristicas = "Reservado, valiente y leal",
                Imagen = "/images/perros/akita-inu.png"
            },
            new Raza 
            {
                Id = 62,
                Nombre = "Alaskan Malamute",
                Peso = "36-43 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-14 años",
                Origen = "Estados Unidos",
                Caracteristicas = "Amigable, leal y juguetón",
                Imagen = "/images/perros/alaskan-malamute.png"
            },
            new Raza 
            {
                Id = 63,
                Nombre = "Bernese Mountain Dog",
                Peso = "36-50 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "7-10 años",
                Origen = "Suiza",
                Caracteristicas = "Tranquilo, afectuoso y fuerte",
                Imagen = "/images/perros/bernese-mountain.png"
            },
            new Raza 
            {
                Id = 64,
                Nombre = "Bloodhound",
                Peso = "36-50 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Bélgica",
                Caracteristicas = "Tierno, obstinado y olfativo",
                Imagen = "/images/perros/bloodhound.png"
            },
            new Raza 
            {
                Id = 65,
                Nombre = "Borzoi",
                Peso = "34-47 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "9-14 años",
                Origen = "Rusia",
                Caracteristicas = "Elegante, tranquilo y reservado",
                Imagen = "/images/perros/borzoi.png"
            },
            new Raza 
            {
                Id = 66,
                Nombre = "Boyero de Berna",
                Peso = "36-50 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "7-10 años",
                Origen = "Suiza",
                Caracteristicas = "Tranquilo, fuerte y buen guardián",
                Imagen = "/images/perros/boyero-berna.png"
            },
            new Raza 
            {
                Id = 67,
                Nombre = "Bull Terrier Miniatura",
                Peso = "11-15 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "11-14 años",
                Origen = "Reino Unido",
                Caracteristicas = "Travieso, valiente y leal",
                Imagen = "/images/perros/bull-terrier-miniatura.png"
            },
            new Raza 
            {
                Id = 68,
                Nombre = "Caniche Estándar",
                Peso = "20-32 kg",
                Tamaño = "Grande",
                EsperanzaVida = "12-15 años",
                Origen = "Francia",
                Caracteristicas = "Inteligente, activo y orgulloso",
                Imagen = "/images/perros/caniche-estandar.png"
            },
            new Raza 
            {
                Id = 69,
                Nombre = "Dogo Argentino",
                Peso = "36-45 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Argentina",
                Caracteristicas = "Leal, atlético y protector",
                Imagen = "/images/perros/dogo-argentino.png"
            },
            new Raza 
            {
                Id = 70,
                Nombre = "Fila Brasileiro",
                Peso = "41-50 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "9-11 años",
                Origen = "Brasil",
                Caracteristicas = "Protector, valiente y leal",
                Imagen = "/images/perros/fila-brasileiro.png"
            },
            new Raza 
            {
                Id = 71,
                Nombre = "Galgo Español",
                Peso = "25-30 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "España",
                Caracteristicas = "Tímido, tranquilo y noble",
                Imagen = "/images/perros/galgo-espanol.png"
            },
            new Raza 
            {
                Id = 72,
                Nombre = "Gran Pirineo",
                Peso = "45-60 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "10-12 años",
                Origen = "Francia",
                Caracteristicas = "Paciente, gentil y protector",
                Imagen = "/images/perros/gran-pirineo.png"
            },
            new Raza 
            {
                Id = 73,
                Nombre = "Komondor",
                Peso = "40-60 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "10-12 años",
                Origen = "Hungría",
                Caracteristicas = "Protector, independiente y leal",
                Imagen = "/images/perros/komondor.png"
            },
            new Raza 
            {
                Id = 74,
                Nombre = "Kuvasz",
                Peso = "35-52 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "10-12 años",
                Origen = "Hungría",
                Caracteristicas = "Protector, inteligente y paciente",
                Imagen = "/images/perros/kuvasz.png"
            },
            new Raza 
            {
                Id = 75,
                Nombre = "Leonberger",
                Peso = "45-77 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "8-9 años",
                Origen = "Alemania",
                Caracteristicas = "Gentil, juguetón y familiar",
                Imagen = "/images/perros/leonberger.png"
            },
            new Raza 
            {
                Id = 76,
                Nombre = "Mastín Napolitano",
                Peso = "50-70 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "8-10 años",
                Origen = "Italia",
                Caracteristicas = "Protector, tranquilo y majestuoso",
                Imagen = "/images/perros/mastin-napolitano.png"
            },
            new Raza 
            {
                Id = 77,
                Nombre = "Perro de Montaña de los Pirineos",
                Peso = "45-60 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "10-12 años",
                Origen = "Francia",
                Caracteristicas = "Protector, valiente y gentil",
                Imagen = "/images/perros/perro-montana-pirineos.png"
            },
            new Raza 
            {
                Id = 78,
                Nombre = "Rhodesian Ridgeback",
                Peso = "32-39 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Zimbabue",
                Caracteristicas = "Digno, inteligente y leal",
                Imagen = "/images/perros/rhodesian-ridgeback.png"
            },
            new Raza 
            {
                Id = 79,
                Nombre = "San Bernardo",
                Peso = "64-120 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "8-10 años",
                Origen = "Suiza",
                Caracteristicas = "Gentil, amable y paciente",
                Imagen = "/images/perros/san-bernardo.png"
            },
            new Raza 
            {
                Id = 80,
                Nombre = "Terranova",
                Peso = "50-68 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "8-10 años",
                Origen = "Canadá",
                Caracteristicas = "Dulce, paciente y nadador",
                Imagen = "/images/perros/terranova.png"
            },
            new Raza 
            {
                Id = 81,
                Nombre = "Weimaraner",
                Peso = "25-40 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-13 años",
                Origen = "Alemania",
                Caracteristicas = "Energético, inteligente y amigable",
                Imagen = "/images/perros/weimaraner.png"
            },
            new Raza 
            {
                Id = 82,
                Nombre = "Wolfhound Irlandés",
                Peso = "48-54 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "6-8 años",
                Origen = "Irlanda",
                Caracteristicas = "Paciente, digno y gentil",
                Imagen = "/images/perros/wolfhound-irlandes.png"
            },
            new Raza 
            {
                Id = 83,
                Nombre = "Tosa Inu",
                Peso = "45-90 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "10-12 años",
                Origen = "Japón",
                Caracteristicas = "Valiente, paciente y silencioso",
                Imagen = "/images/perros/tosa-inu.png"
            },
            new Raza 
            {
                Id = 84,
                Nombre = "Perro Lobo Checoslovaco",
                Peso = "20-26 kg",
                Tamaño = "Grande",
                EsperanzaVida = "12-16 años",
                Origen = "Checoslovaquia",
                Caracteristicas = "Activo, leal y resistente",
                Imagen = "/images/perros/lobo-checoslovaco.png"
            },
            new Raza 
            {
                Id = 85,
                Nombre = "Perro de Agua Español",
                Peso = "14-22 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "España",
                Caracteristicas = "Fiel, trabajador y alegre",
                Imagen = "/images/perros/agua-espanol.png"
            },
            new Raza 
            {
                Id = 86,
                Nombre = "Perro de Presa Canario",
                Peso = "40-60 kg",
                Tamaño = "Grande",
                EsperanzaVida = "9-11 años",
                Origen = "España",
                Caracteristicas = "Tranquilo, seguro y noble",
                Imagen = "/images/perros/presa-canario.png"
            },
            new Raza 
            {
                Id = 87,
                Nombre = "Perro Pastor Catalán",
                Peso = "18-20 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "España",
                Caracteristicas = "Vivaz, inteligente y fiel",
                Imagen = "/images/perros/pastor-catalan.png"
            },
            new Raza 
            {
                Id = 88,
                Nombre = "Perro Pastor Vasco",
                Peso = "18-33 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "11-13 años",
                Origen = "España",
                Caracteristicas = "Activo, alerta y trabajador",
                Imagen = "/images/perros/pastor-vasco.png"
            },
            new Raza 
            {
                Id = 89,
                Nombre = "Perro Pastor Mallorquín",
                Peso = "35-40 kg",
                Tamaño = "Grande",
                EsperanzaVida = "12-14 años",
                Origen = "España",
                Caracteristicas = "Fuerte, leal y protector",
                Imagen = "/images/perros/pastor-mallorquin.png"
            },
            new Raza 
            {
                Id = 90,
                Nombre = "Perro Pastor Garafiano",
                Peso = "24-35 kg",
                Tamaño = "Mediano-Grande",
                EsperanzaVida = "10-12 años",
                Origen = "España",
                Caracteristicas = "Tranquilo, obediente y rústico",
                Imagen = "/images/perros/pastor-garafiano.png"
            },
            new Raza 
            {
                Id = 91,
                Nombre = "Affenpinscher",
                Peso = "3-4 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-14 años",
                Origen = "Alemania",
                Caracteristicas = "Curioso, divertido y testarudo",
                Imagen = "/images/perros/affenpinscher.png"
            },
            new Raza 
            {
                Id = 92,
                Nombre = "Azawakh",
                Peso = "15-25 kg",
                Tamaño = "Grande",
                EsperanzaVida = "12-15 años",
                Origen = "África",
                Caracteristicas = "Elegante, independiente y rápido",
                Imagen = "/images/perros/azawakh.png"
            },
            new Raza 
            {
                Id = 93,
                Nombre = "Barbet",
                Peso = "19-28 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "Francia",
                Caracteristicas = "Alegre, inteligente y nadador",
                Imagen = "/images/perros/barbet.png"
            },
            new Raza 
            {
                Id = 94,
                Nombre = "Beauceron",
                Peso = "30-45 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-12 años",
                Origen = "Francia",
                Caracteristicas = "Inteligente, valiente y leal",
                Imagen = "/images/perros/beauceron.png"
            },
            new Raza 
            {
                Id = 95,
                Nombre = "Bergamasco",
                Peso = "26-38 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "13-15 años",
                Origen = "Italia",
                Caracteristicas = "Paciente, observador y rústico",
                Imagen = "/images/perros/bergamasco.png"
            },
            new Raza 
            {
                Id = 96,
                Nombre = "Boerboel",
                Peso = "60-90 kg",
                Tamaño = "Gigante",
                EsperanzaVida = "9-11 años",
                Origen = "Sudáfrica",
                Caracteristicas = "Protector, seguro y dominante",
                Imagen = "/images/perros/boerboel.png"
            },
            new Raza 
            {
                Id = 97,
                Nombre = "Braco de Weimar",
                Peso = "25-40 kg",
                Tamaño = "Grande",
                EsperanzaVida = "10-13 años",
                Origen = "Alemania",
                Caracteristicas = "Energético, inteligente y amigable",
                Imagen = "/images/perros/braco-weimar.png"
            },
            new Raza 
            {
                Id = 98,
                Nombre = "Cirneco del Etna",
                Peso = "10-12 kg",
                Tamaño = "Mediano",
                EsperanzaVida = "12-14 años",
                Origen = "Italia",
                Caracteristicas = "Ágil, vivaz y resistente",
                Imagen = "/images/perros/cirneco-etna.png"
            },
            new Raza 
            {
                Id = 99,
                Nombre = "Dandie Dinmont Terrier",
                Peso = "8-11 kg",
                Tamaño = "Pequeño",
                EsperanzaVida = "12-15 años",
                Origen = "Reino Unido",
                Caracteristicas = "Independiente, valiente y afectuoso",
                Imagen = "/images/perros/dandie-dinmont.png"
            },
            new Raza 
            {
                Id = 100,
                Nombre = "Xoloitzcuintle",
                Peso = "4-20 kg",
                Tamaño = "Variado",
                EsperanzaVida = "13-18 años",
                Origen = "México",
                Caracteristicas = "Tranquilo, alerta y leal",
                Imagen = "/images/perros/xoloitzcuintle.png"
            }
        };
    }
}