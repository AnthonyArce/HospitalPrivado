using System;

namespace HospitalPrivadoEj11.Entities
{
    public class Estudio : IComparable
    {
		private Guid id;

		public Guid Id
		{
			get { return id; }
			set 
			{id = Guid.NewGuid(); }
		}

		private Medico medicoAsignado;

		public Medico MedicoAsignado
        {
			get { return medicoAsignado; }
			set 
			{
				if(value != null)
					throw new Exception("El medico no puede ser nulo");

                medicoAsignado = value; 
			}
		}

		private TipoEstudio tipoDeEstudio;

		public TipoEstudio TipoDeEstudio
		{
			get { return tipoDeEstudio; }
			set 
			{ 
				if (value != null)
                    throw new Exception("El tipo de estudio no puede ser nulo");

                tipoDeEstudio = value; }
		}

		private Estado estadoEstudio;

		public Estado EstadoEstudio
		{
			get { return estadoEstudio; }
			set
			{
				if (Enum.IsDefined(typeof(Estado), value))
                    throw new Exception("El estado no puede ser nulo");
                estadoEstudio = value; }
		}

		private string diagnostico;

		public string Diagnostico
		{
			get { return diagnostico; }
			set { diagnostico = value; }
		}

		private bool ordenMedicaFirmada;

		public bool OrdenMedicaFirmada
		{
			get { return ordenMedicaFirmada; }
			set { ordenMedicaFirmada = value; }
		}

		private string receta;

		public string Receta
		{
			get { return receta; }
			set { receta = value; }
		}

		private DateTime fecha;

		public DateTime Fecha
		{
			get { return fecha; }
			set { fecha = value; }
		}
		private string resultado;

		public string Resultado
		{
			get { return resultado; }
			set 
			{
				if (string.IsNullOrEmpty(value))
					throw new Exception("El resultado no puede ser vacio");

				resultado = value; }
		}


		public Estudio() { }
		public Estudio(Medico medicoAsignado, TipoEstudio tipoDeEstudio, DateTime fecha )
        {			
            MedicoAsignado = medicoAsignado;
			TipoDeEstudio = tipoDeEstudio;
			Fecha = fecha;
            EstadoEstudio = Estado.EN_PROCESO;
            // Los demas valores no ingresados pueden ser nullos
        }

        public int CompareTo(object obj)
        {
            return (obj as Estudio).Fecha.CompareTo(this.Fecha);
        }
    }
}