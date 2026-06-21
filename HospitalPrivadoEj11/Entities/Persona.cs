using System;

namespace HospitalPrivadoEj11.Entities
{
	abstract public class Persona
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
					throw new Exception("El nombre no puede ser vacio");

                nombre = value; }
		}

		public Persona() { }
		public Persona(int id ,string nombre)
		{
			Id = id;
			Nombre = nombre;
        }
	}
}
