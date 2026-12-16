using System.Collections.Generic;
using UnityEngine;

namespace FugaDelMisti.NivelesFinales
{
    public enum CategoriaPrueba
    {
        Fotografias,
        Muestras,
        Documentos,
        Registros,
        ArchivosDigitales
    }

    public sealed class DefinicionPrueba
    {
        public string Id;
        public string Nombre;
        public string Tipo;
        public CategoriaPrueba Categoria;
        public int Nivel;
        public string Descripcion;
        public bool Obligatoria;
        public string LegacyLevelKey;
    }

    public static class DatosExpedienteFinal
    {
        public const string MensajeAmbientalFinal =
            "La contaminación y el daño al patrimonio no deben quedar ocultos. " +
            "Informarse, conservar evidencias y denunciar las actividades ilegales " +
            "son pasos importantes para proteger nuestro entorno. " +
            "El futuro del Misti también depende de nuestras acciones.";

        public static readonly DefinicionPrueba[] TodasLasPruebas =
        {
            new DefinicionPrueba
            {
                Id = "PR-001",
                Nombre = "Fotografía de residuos",
                Tipo = "Fotografía",
                Categoria = CategoriaPrueba.Fotografias,
                Nivel = 1,
                Descripcion = "Bolsas de residuos apiladas en una azotea del Centro.",
                Obligatoria = true,
                LegacyLevelKey = "FugaDelMisti.AzoteasI.Completed"
            },
            new DefinicionPrueba
            {
                Id = "PR-002",
                Nombre = "Fotografía del vertido",
                Tipo = "Fotografía de vertido",
                Categoria = CategoriaPrueba.Fotografias,
                Nivel = 2,
                Descripcion = "Una tubería descarga residuos hacia el canal.",
                Obligatoria = true,
                LegacyLevelKey = "FugaDelMisti.Nivel2.Completed"
            },
            new DefinicionPrueba
            {
                Id = "PR-003",
                Nombre = "Guía de transporte",
                Tipo = "Registro de transporte",
                Categoria = CategoriaPrueba.Registros,
                Nivel = 2,
                Descripcion = "Documento de traslado clandestino hacia las afueras.",
                Obligatoria = true,
                LegacyLevelKey = "FugaDelMisti.Nivel2.Completed"
            },
            new DefinicionPrueba
            {
                Id = "PR-004",
                Nombre = "Muestra de agua",
                Tipo = "Muestra de agua",
                Categoria = CategoriaPrueba.Muestras,
                Nivel = 3,
                Descripcion = "El frasco contiene agua contaminada del conducto afectado.",
                Obligatoria = true,
                LegacyLevelKey = "FugaDelMisti.Nivel3.Completed"
            },
            new DefinicionPrueba
            {
                Id = "PR-005",
                Nombre = "Fotografía del contenedor sellado",
                Tipo = "Fotografías",
                Categoria = CategoriaPrueba.Fotografias,
                Nivel = 4,
                Descripcion = "La fotografía documenta el almacenamiento irregular.",
                LegacyLevelKey = "FugaDelMisti.Nivel4.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-006",
                Nombre = "Muestra del colector",
                Tipo = "Muestra de agua",
                Categoria = CategoriaPrueba.Muestras,
                Nivel = 5,
                Descripcion = "La muestra proviene del colector principal.",
                LegacyLevelKey = "FugaDelMisti.Nivel5.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-011",
                Nombre = "Guía de transporte",
                Tipo = "Documento",
                Categoria = CategoriaPrueba.Documentos,
                Nivel = 4,
                Descripcion = "La guía identifica un traslado de la organización.",
                LegacyLevelKey = "FugaDelMisti.Nivel4.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-007",
                Nombre = "Registro de la planta",
                Tipo = "Registro",
                Categoria = CategoriaPrueba.Registros,
                Nivel = 6,
                Descripcion = "El registro confirma los vertidos hacia el río Chili.",
                LegacyLevelKey = "FugaDelMisti.Nivel6.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-008",
                Nombre = "Registro industrial",
                Tipo = "Registro",
                Categoria = CategoriaPrueba.Registros,
                Nivel = 7,
                Descripcion = "El documento describe las descargas de la planta.",
                LegacyLevelKey = "FugaDelMisti.Nivel7.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-012",
                Nombre = "Guía de transporte",
                Tipo = "Documento",
                Categoria = CategoriaPrueba.Documentos,
                Nivel = 6,
                Descripcion = "La guía identifica un traslado de la organización.",
                LegacyLevelKey = "FugaDelMisti.Nivel6.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-009",
                Nombre = "Archivo digital",
                Tipo = "Archivo digital",
                Categoria = CategoriaPrueba.ArchivosDigitales,
                Nivel = 8,
                Descripcion = "El archivo registra rutas y responsables de las operaciones.",
                LegacyLevelKey = "FugaDelMisti.Nivel8.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-010",
                Nombre = "Fotografía de afectación arqueológica",
                Tipo = "Fotografía",
                Categoria = CategoriaPrueba.Fotografias,
                Nivel = 9,
                Descripcion = "La fotografía muestra daños en la zona arqueológica.",
                LegacyLevelKey = "FugaDelMisti.Nivel9.Completed",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-016",
                Nombre = "Memorando de vertido en ladera",
                Tipo = "Documento interno",
                Categoria = CategoriaPrueba.Documentos,
                Nivel = 10,
                Descripcion = "Memorando técnico que autoriza la descarga ilegal de residuos en la ladera arqueológica del Misti.",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-017",
                Nombre = "Fotografía de afectación patrimonial",
                Tipo = "Fotografía de zona arqueológica",
                Categoria = CategoriaPrueba.Fotografias,
                Nivel = 10,
                Descripcion = "Evidencia fotográfica adicional de andenes arqueológicos dañados y cubiertos por desechos.",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-018",
                Nombre = "Archivo principal de operaciones",
                Tipo = "Archivo digital",
                Categoria = CategoriaPrueba.ArchivosDigitales,
                Nivel = 11,
                Descripcion = "Memoria encriptada extraída de la cámara del líder con órdenes, rutas y personal involucrado.",
                Obligatoria = true
            },
            new DefinicionPrueba
            {
                Id = "PR-019",
                Nombre = "Registro maestro de denuncia",
                Tipo = "Registro de transporte",
                Categoria = CategoriaPrueba.Registros,
                Nivel = 12,
                Descripcion = "Prueba final que consolida los traslados ilegales y las firmas de autorización para la denuncia.",
                Obligatoria = true
            }
        };

        public static string TituloNivel(int nivel)
        {
            switch (nivel)
            {
                case 10: return "Nivel 10 · Borde del Misti II";
                case 11: return "Nivel 11 · La Huida I";
                case 12: return "Nivel 12 · La Huida II";
                default: return "Nivel " + nivel;
            }
        }

        public static string ObjetivoInicial(int nivel)
        {
            switch (nivel)
            {
                case 10: return "Escala los andenes del Misti y reúne el documento (PR-016) y la fotografía (PR-017).";
                case 11: return "Infíltrate en operaciones, derrota al Líder y obtén el archivo principal (PR-018).";
                case 12: return "Sobrevive a la persecución, vence al Líder final y transmite el expediente (PR-019).";
                default: return "Alcanza la Plataforma de Extracción.";
            }
        }

        public static string ClaveNivelCompletado(int nivel) => $"FugaDelMisti.Nivel{nivel}.Completed";

        public static string ClaveCombustible(int nivel) =>
            nivel == 1 ? "FugaDelMisti.AzoteasI.Completed.fuel" : $"FugaDelMisti.Nivel{nivel}.Completed.fuel";

        public static float ObtenerCombustibleEntrada(int nivel)
        {
            if (nivel == 10)
            {
                if (PlayerPrefs.HasKey(ClaveCombustible(3)))
                    return Mathf.Clamp(PlayerPrefs.GetFloat(ClaveCombustible(3), 10f), 0f, 10f);
                return 10f;
            }
            return Mathf.Clamp(PlayerPrefs.GetFloat(ClaveCombustible(nivel - 1), 10f), 0f, 10f);
        }

        public static string ClavePrueba(string id) => "FugaDelMisti.Prueba." + id;

        public static bool EstaPruebaConfirmada(DefinicionPrueba prueba)
        {
            if (prueba == null) return false;
            if (!string.IsNullOrEmpty(prueba.LegacyLevelKey))
                return PlayerPrefs.GetInt(prueba.LegacyLevelKey, 0) == 1;
            return PlayerPrefs.GetInt(ClavePrueba(prueba.Id), 0) == 1;
        }

        public static void ConfirmarPrueba(string id)
        {
            PlayerPrefs.SetInt(ClavePrueba(id), 1);
        }

        public static string NombreCategoria(CategoriaPrueba cat)
        {
            switch (cat)
            {
                case CategoriaPrueba.Fotografias: return "Fotografías";
                case CategoriaPrueba.Muestras: return "Muestras";
                case CategoriaPrueba.Documentos: return "Documentos";
                case CategoriaPrueba.Registros: return "Registros";
                case CategoriaPrueba.ArchivosDigitales: return "Archivos digitales";
                default: return "Otros";
            }
        }

        public static List<DefinicionPrueba> PruebasDeNivel(int nivel)
        {
            var lista = new List<DefinicionPrueba>();
            foreach (var p in TodasLasPruebas)
                if (p.Nivel == nivel) lista.Add(p);
            return lista;
        }
    }
}
