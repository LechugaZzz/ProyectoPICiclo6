using BackProyectoIntegrador.Service.DTO;

namespace BackProyectoIntegrador.Service.Serv
{
    public interface IMarketingService
    {
        BuyerPersonaResponse ObtenerBuyerPersona(int idEvaluacion);
        ReporteFinalDTO GenerarReporteFinal(int idEvaluacion);
        PosicionamientoResponse ObtenerPosicionamiento(int idEvaluacion);
    }
}
