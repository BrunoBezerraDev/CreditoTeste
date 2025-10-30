using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{    
    public static class ClienteStorage
    {
        // ConcurrentDictionary para segurança em acessos concorrentes
        public static readonly ConcurrentDictionary<Guid, ClienteDTO> Clientes = new();
    }
}
