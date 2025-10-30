using blazor3.Components.Data;
using System.Runtime.CompilerServices;

namespace blazor3.Components.Servicios
{
    public class ServicioControlador
    {
        private readonly ServicioJuegos _servicioJuegos;

        public ServicioControlador(ServicioJuegos servicioJuegos)
        {
            _servicioJuegos = servicioJuegos;
        }

        public async Task<List<Juego>> ObtenerJuegos()
        {
            return await _servicioJuegos.ObtenerJuegos();
        }

        public async Task AgregarJuego(Juego juego)
        {
            juego.Identificador = await GenerarNuevoId();
            await _servicioJuegos.AgregarJuego(juego);
        }

        private async Task<int> GenerarNuevoId()
        {
            var juegos = await _servicioJuegos.ObtenerJuegos();
            return juegos.Any() ? juegos.Max(t => t.Identificador) + 1 : 1;
        }


    }
}
