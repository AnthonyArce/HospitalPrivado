using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalPrivadoEj11.Entities
{
    public class Especialidad
    {
		private Guid id;

		public Guid Id
		{
			get { return id; }
			set { id = Guid.NewGuid(); }
		}

		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set 
			{
				if(string.IsNullOrEmpty(value))
					throw new Exception("El nombre de la especialidad no puede ser vacio");

				nombre = value;
            }
		}

		private List<TipoEstudio> estudios = new List<TipoEstudio>();

		public List<TipoEstudio> Estudios
		{
			get { return estudios; }
			set { estudios = value; }
		}

		public Especialidad() { }
		public Especialidad(string nombre) 
		{
			Nombre = nombre;
		}
    }
}
