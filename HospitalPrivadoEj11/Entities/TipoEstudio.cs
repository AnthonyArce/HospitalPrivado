using System;

namespace HospitalPrivadoEj11.Entities
{
    public class TipoEstudio
    {
        private Guid id;

		public Guid Id
		{
			get { return id; }
			set { id = Guid.NewGuid(); }
		}

		private double costo;

		public double Costo
		{
			get { return costo; }
			set
			{
				if(value < 0)
					throw new Exception("El costo no puede ser negativo");

                costo = value;
			}
		}

		private int cupo;

		public int Cupo
		{
			get { return cupo; }
			set 
			{
				if(value < 0)
                    throw new Exception("El cupo no puede ser negativo");

                cupo = value;
			}
		}

		private string nombreEstudio;

		public string NombreEstudio
		{
			get { return nombreEstudio; }
			set 
			{
				if (string.IsNullOrEmpty(value))
					throw new Exception("El nombre del estudio no puede estar vacio");

				nombreEstudio = value; }
		}

		public TipoEstudio() { }
        public TipoEstudio(double costo, int cupo, string nombreEstudio) 
		{
			Costo = costo;
			Cupo = cupo;
            NombreEstudio = nombreEstudio;
        }

    }
}