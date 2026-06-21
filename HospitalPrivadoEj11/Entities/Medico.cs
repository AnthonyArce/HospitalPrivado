using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalPrivadoEj11.Entities
{
    public class Medico: Persona
    {
		private List<Especialidad> especialidades = new List<Especialidad>();
				
		public List<Especialidad> Especialidades
		{
			get { return especialidades; }
			set { especialidades = value; }
		}

        public Medico() { }
		public Medico(int id, string nombre) : base(id, nombre) { }

    }
}
