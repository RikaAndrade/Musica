using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Musica.Models
{
    [Table("Musicas")]
    public class Musica
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id_Cancion { get; set; }

        public string Titulo { get; set; }

        public int duracion { get; set; }

        public string Año_Lanzamiento { get; set; }

        public string Foto { get; set; }

        public virtual Artista Artistas { get; set; }


    }
}
