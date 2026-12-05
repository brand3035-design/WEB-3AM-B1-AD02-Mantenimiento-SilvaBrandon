namespace AutoControl360.Models
{
    // Resultado que devuelve la capa de negocio al controlador
    public class ResultadoOperacion
    {
        public bool Exito => Errores.Count == 0;
        public string Mensaje { get; set; } = string.Empty;

        // Clave = nombre del campo (o "" para errores generales), Valor = mensaje
        public Dictionary<string, string> Errores { get; } = new();

        public void AgregarError(string campo, string mensaje)
        {
            if (!Errores.ContainsKey(campo))
            {
                Errores.Add(campo, mensaje);
            }
        }
    }
}
