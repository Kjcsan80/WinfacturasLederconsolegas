using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Winfacturas.Clases
{
    public class LoginResult
    {
        /// <summary>
        /// Session ID devuelto por SAP B1 Service Layer.
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// Número de usuario o ID del usuario (opcional).
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Fecha de expiración de la sesión (opcional).
        /// </summary>
        public DateTime? Expiration { get; set; }

        /// <summary>
        /// Cookie completo para cabeceras HTTP (opcional).
        /// </summary>
        public string Cookie => $"B1SESSION={SessionId}";
    }


}
