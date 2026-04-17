namespace BackProyectoIntegrador.Service.Serv
{
    public interface IPdfService
    {
        byte[] GenerarPdfDesdeHtml(string contenidoHtml);
    }
}
