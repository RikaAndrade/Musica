using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Musica.Models
{
    [Table("Artistas")]
    public class Artista
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id_Artista { get; set; }

        public string Nombre { get; set; }

        public string Genero { get; set; }

        public string Pais { get; set; }


    }
}
