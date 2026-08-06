namespace CasoEstudio2.Services
{
    /// <summary>
    /// Se lanza cuando una llamada HTTP a una API externa (Inventory.API u Orders.API)
    /// falla por motivos de conectividad (API caída, timeout, DNS, etc.),
    /// para diferenciarlo de un rechazo de negocio (400/404) que la API sí devuelve
    /// intencionalmente.
    /// </summary>
    public class ApiNoDisponibleException : Exception
    {
        public ApiNoDisponibleException(string nombreApi, Exception innerException)
            : base($"No fue posible comunicarse con {nombreApi}. Verifique que el servicio esté en ejecución.", innerException)
        {
        }
    }
}