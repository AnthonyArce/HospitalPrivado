using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalPrivadoEj11.Entities
{
    public class Paciente: Persona
    {
		private List<Estudio> historiaClinica = new List<Estudio>();

		public List<Estudio> HistoriaClinica
		{
			get { return historiaClinica; }
			set { historiaClinica = value; }
		}

		public Paciente() { }
		public Paciente(int id, string nombre) : base(id, nombre)
        {
        }
    }
}
