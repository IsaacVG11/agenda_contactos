using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace agenda_contactos
{
    class Contacto
    {
        public byte Id { get; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string Correo {  get; set; }
        public string Direccion {  get; set; }

        public Contacto(byte id, string nombreCompleto, string telefono, string correo, string direccion)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Telefono = telefono;
            Correo = correo;
            Direccion = direccion;
        }

        public override string ToString()
        {
            return $"ID: {Id} - Nombre: {NombreCompleto} - #: {Telefono} - Correo: {Correo} - Dirección: {Direccion}";
        }

    }
}
