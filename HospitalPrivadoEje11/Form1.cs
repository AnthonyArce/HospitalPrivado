using HospitalPrivadoEj11.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalPrivadoEje11
{
    public partial class Form1 : Form
    {

        //List<Estudio> estudios = new List<Estudio>();
        List<Medico> medicos = new List<Medico>();
        List<Paciente> pacientes = new List<Paciente>();
        List<Especialidad> especialidades = new List<Especialidad>();

        //List<TipoEstudio> tiposDeEstudio = new List<TipoEstudio>();
        public Form1()
        {
            InitializeComponent();
        }


        #region Punto 2 derivaciones
        public bool DerivarEstudio(Guid idPaciente, Guid idEspecialidad, Guid idEstudioActual, Guid medicoAsignado, Guid IdTipoDeEstudioDerivado)
        {
            try
            {
                var paciente = pacientes.Find(e => e.Id == idPaciente);
                if (paciente == null) throw new Exception("Paciente no encontrado");

                var estudioActual = paciente.HistoriaClinica
                    .Find(e => e.Id == idEstudioActual);

                if (estudioActual == null) throw new Exception("Estudio no encontrado");
                estudioActual.EstadoEstudio = Estado.FINALIZADO;


                var medico = medicos.Find(m => m.Id == medicoAsignado);
                if (medico == null) throw new Exception("Medico no encontrado");

                var especialidad = especialidades.Find(e => e.Id == idEspecialidad);
                if (especialidad == null) throw new Exception("Especialidad no encontrada");

                var tipoDeEstudioDerivado = especialidad.Estudios.Find(t => t.Id == IdTipoDeEstudioDerivado);
                if (tipoDeEstudioDerivado == null) throw new Exception("Estudio derivado no encontrado");

                Estudio nuevoEstudio = new Estudio(medico, tipoDeEstudioDerivado, DateTime.Now);

                paciente.HistoriaClinica.Add(nuevoEstudio);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al derivar el estudio");
            }

        }
        #endregion

        #region Punto 3 registrar resultados
        public bool registrarResultados(Guid idPaciente, Guid idEstudio, string resultado)
        {
            try
            {
                var paciente = pacientes.Find(p => p.Id == idPaciente);
                var estudio = paciente.HistoriaClinica.Find(e => e.Id == idEstudio);

                estudio.Resultado = resultado;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al registrar el resultado");
            }

        }
        #endregion


        #region Punto 4 Generar receta
        public bool GenerarReceta(Guid idPaciente, Guid idEstudio, string receta)
        {
            try
            {
                var paciente = pacientes.Find(p => p.Id == idPaciente);
                var estudio = paciente.HistoriaClinica.Find(e => e.Id == idEstudio);

                estudio.Receta = receta;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al registrar el resultado");
            }

        }
        #endregion

        #region Punt 5 Listar historia clinica forma descendiente por fecha
        public List<Estudio> ListarHistoriaClinicaDescendente(Guid idPaciente)
        {
            try
            {
                Paciente paciente = pacientes.Find(p => p.Id == idPaciente);
                var historiasClinicas = paciente.HistoriaClinica.ToList();
                historiasClinicas.Sort();

                return historiasClinicas;
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al listar la historia clinica");
            }
        }
        #endregion

        #region Punto 7
        public List<Estudio> ListarHistorialClinicoPorEspecialidad(Guid idPaciente, Guid idEspecialidad)
        {
            try
            {

                Paciente paciente = pacientes.Find(p => p.Id == idPaciente);

                if (paciente == null)
                    throw new Exception("Paciente no encontrado");

                var especialidad = especialidades.Find(e => e.Id == idEspecialidad);

                var listaIdEstudios = especialidad.Estudios
                    .Select(e => e.Id)
                    .ToList();

                var resultado = paciente.HistoriaClinica
                    .Where(e => listaIdEstudios.Contains(e.TipoDeEstudio.Id))
                    .ToList();

                return resultado;
            }
            catch (Exception ex)
            {
                throw new Exception("Hubo un error al listar la historia clinica por especialidad");
            }
        }

        #endregion

        #region Punto 8
        public double gananciaT() 
        {
            double total = 0;

            foreach (Paciente paciente in pacientes)
            {
                foreach (Estudio estudio in paciente.HistoriaClinica)
                {
                    if (estudio.EstadoEstudio == Estado.FINALIZADO)
                    {
                        double costoBase = estudio.TipoDeEstudio.Costo;
                        int cantEspecialidades = estudio.MedicoAsignado.Especialidades.Count;
                        double costoExtra = estudio.TipoDeEstudio.Costo * estudio.MedicoAsignado.Especialidades.Count * 0.17;

                        total += costoBase + costoExtra;
                    }                       
                }
            }

            return total;
        }
        #endregion

    }
}