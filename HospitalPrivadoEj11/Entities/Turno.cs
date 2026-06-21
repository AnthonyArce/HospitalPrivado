using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalPrivadoEj11.Entities
{
    public class Turno
    {
		private Medico medico = new Medico();

		public Medico MyProperty
		{
			get { return medico ; }
			set { medico = value; }
		}

		private Paciente paciente = new Paciente();

		public Paciente Paciente
		{
			get { return paciente; }
			set { paciente = value; }
		}

		private DateTime fechaTurno;

		public DateTime FechaTurno
		{
			get { return fechaTurno; }
			set { fechaTurno = value; }
		}

	}
}
