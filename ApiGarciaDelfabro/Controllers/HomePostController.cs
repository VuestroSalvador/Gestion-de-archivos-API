using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace ApiGarciaDelfabro.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomePostController : ControllerBase
    {
        [HttpPost("Crear-Carpeta")]
        public string crearcarpeta()
        {             

            string rutacarpeta = Path.Combine("C:\\Users\\Salvador\\source\\repos\\ApiGarciaDelfabro", "DataFiles");

            if (Directory.Exists(rutacarpeta))
            {
                return "La carpeta ya existe";
            }
            else
            {
                Directory.CreateDirectory(rutacarpeta);
                return "Carpeta creada con exito";
            }
        }

        [HttpPost("archivos/{nombreArchivo}")]

        public string creararchivo(string nombreArchivo)
        {
            string ubicacionarchivo = Path.Combine("C:\\Users\\Salvador\\source\\repos\\ApiGarciaDelfabro","DataFiles", nombreArchivo + ".txt");

            if (System.IO.File.Exists(ubicacionarchivo)) {

                return $"El archivo {nombreArchivo} ya existe";
            }
            else
            {
                System.IO.File.WriteAllText(ubicacionarchivo, "Escritura de relleno en el archivo");
                return $"Archivo {nombreArchivo} creado con exito";
            }
        


        }

        [HttpDelete("archivos/{nombreArchivo}")]
        public string eliminararchivo(string nombreArchivo)
        {
        string ubicacionarchivo = Path.Combine("C:\\Users\\Salvador\\source\\repos\\ApiGarciaDelfabro", "DataFiles", nombreArchivo + ".txt");

        if(System.IO.File.Exists(ubicacionarchivo)) {
            System.IO.File.Delete(ubicacionarchivo);
            return $"El archivo {nombreArchivo} ha sido eliminado con exito";
        }
        else
        {
            return $"El archivo {nombreArchivo} no existe";
        }

        }
    }
}
