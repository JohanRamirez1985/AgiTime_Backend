using Compartido;
using Compartido.Constantes;
using Compartido.DTOs;
using Compartido.Metodos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Compartido.Data;
using Compartido.Data.Modelos;

namespace Parametros.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParametrosController : ControllerBase
    {
        private readonly GeneralContext ContextGene;
        private readonly FactoryContext ContextFact;
        private readonly IConfiguration configuracion;

        public ParametrosController(GeneralContext gen, FactoryContext fac, IConfiguration config)
        {
            ContextGene = gen;
            ContextFact = fac;
            configuracion = config;
        }

        [HttpGet("tipodocumento")]
        public async Task<IActionResult> ObtenerTiposDocumento([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                //var empresa = await ValidacionEmpresa.ObtenerEmpresaPorSubdominio(Request.Host.Host, ContextGene);
                //var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.TipoDocumentos.OrderBy(o => o.nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay tipos de documento registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("ciudades")]
        public IActionResult ObtenerCiudades([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Ciudads.OrderBy(o => o.nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay ciudades registradas",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("genero")]
        public IActionResult ObtenerGeneros([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Generos.OrderBy(o => o.nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay generos registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("rol")]
        public IActionResult ObtenerRoles([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Rols.OrderBy(o => o.nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay roles registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("sede")]
        public IActionResult ObtenerSedes([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Sedes.Where(e => e.estado == Estados.Activo).OrderBy(o => o.Nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay sedes registradas",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("allSedes")]
        public IActionResult AllSedes([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Sedes.OrderBy(o => o.Nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay sedes registradas",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("agenda")]
        public IActionResult ObtenerAgenda([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                // Ordenado por la hora (valor) para que los horarios salgan en orden aunque se inserten después
                var lista = ContextBD.Agenda.Where(e => e.estado == true).OrderBy(o => o.valor).ThenBy(o => o.id).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay agenda registrada",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("usuarios")]
        public IActionResult ObtenerUsuarios([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var usuario = ContextBD.Usuarios
                            .Include(u => u.generoNavigation)
                            .Include(u => u.tipoDocumentoNavigation)
                            .Include(u => u.sedeNavigation)
                            .Include(u => u.idRols)
                            .Where(e => e.estado == Estados.Activo && !e.idRols.Any(r => r.nombre == "SuperAdmin"))
                            .OrderBy(o => o.nombre)
                            .ToList();

                var lista = new List<UsuarioDTO>();

                foreach (var usu in usuario)
                {
                    var primerRol = usu.idRols.FirstOrDefault();

                    lista.Add(new UsuarioDTO
                    {
                        Id = usu.id,
                        Nombre = usu.nombre,
                        Correo = usu.correo,
                        Password = usu.password,
                        Telefono = usu.telefono,
                        FechaNacimiento = usu.fechaNacimiento,
                        Genero = usu.genero,
                        TipoDocumento = usu.tipoDocumento,
                        Sede = usu.sede,
                        Documento = usu.documento,
                        Estado = usu.estado,
                        FechaCreacion = usu.fechaCreacion,
                        recurso = usu.recurso,
                        Porcentaje = usu.porcentaje,

                        NombreGenero = usu.generoNavigation?.nombre,
                        NombreTipoDocumento = usu.tipoDocumentoNavigation?.nombre,
                        NombreSede = usu.sedeNavigation?.Nombre,

                        rol = primerRol?.id ?? 0,
                        NombreRol = primerRol?.nombre
                    });
                }

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay usuarios registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("recursos")]
        public IActionResult ObtenerRecursos([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Recursos
                                     .Where(e => e.estado == Estados.Activo)
                                     .OrderBy(o => o.nombre).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay recursos registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("recursosAgenda")]
        public IActionResult ObtenerRecursosAgenda([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            bool valida = false;
            object listaUsuario;

            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var usu = ContextBD.Usuarios
                                     .Where(e => e.estado == Estados.Activo 
                                            && e.recurso == true)
                                     .OrderBy(o => o.nombre).ToList();

                if (usu == null || usu.Count == 0)
                {
                    var rec = ContextBD.Recursos
                                       .Where(e => e.estado == Estados.Activo)
                                       .OrderBy(o => o.nombre).ToList();

                    if (rec == null || rec.Count == 0)
                    {
                        return Ok(new
                        {
                            mensaje = "No hay recursos registrados",
                            exito = false
                        });
                    }
                    else
                    {
                        valida = true;
                        listaUsuario = rec;
                    }
                }
                else
                    listaUsuario = usu;

                var lista = new
                {
                    mostarSede = valida,
                    usuario = listaUsuario
                };

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("empresas")]
        public IActionResult ObtenerEmpresas()
        {
            string nombreBase = string.Empty;
            try
            {
                var lista = ContextGene.Empresas
                    .Where(e => e.estado == Estados.Activo)
                    .OrderBy(o => o.nombre)
                    .Select(e => new
                    {
                        e.id,
                        e.nombre,
                        e.nit,
                        e.logo,
                        e.conexionBD,
                        e.subDominio,
                        e.estado,
                        e.telefono,
                        e.servicio,
                        e.ordenes,
                        e.recursoMultiple,
                        Apariencia = ContextGene.Apariencia
                            .Where(a => a.empresa == e.id && a.estado == true)
                                .Select(a => new
                                {
                                    a.id,
                                    a.tipoLetra,
                                    a.colorLetra,
                                    a.colorFondo,
                                    a.colorPiePagina,
                                    a.colorCabecera,
                                    a.colorLetraPiePagina,
                                    a.colorLetraCabecera,
                                    a.estado,
                                })
                                .FirstOrDefault()
                    }).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay empresas registradas",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("servicios")]
        public IActionResult ObtenerServicios([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                List<object> lista;

                if (empresa.servicio == true)
                {
                    lista = (from s in ContextBD.Servicios
                             join sr in ContextBD.ServiciosRecursos on s.id equals sr.servicio
                             join sp in ContextBD.ServiciosParametros on s.id equals sp.servicio
                             join u in ContextBD.Usuarios on sr.recurso equals u.id
                             where s.estado == Estados.Activo
                             orderby s.orden
                             select new
                             {
                                 s.id,
                                 s.nombre,
                                 s.valor,
                                 s.tiempo,
                                 s.sede,
                                 recurso = u.id,
                                 nombre_recurso = u.nombre,
                                 sp.alterno,
                                 s.cliente
                             }).Cast<object>().ToList();
                }
                else
                {
                    if (empresa.recursoMultiple == true)
                    {
                        lista = (from s in ContextBD.Servicios
                                 join sr in ContextBD.ServiciosRecursos on s.id equals sr.servicio
                                 join u in ContextBD.Usuarios on sr.recurso equals u.id
                                 where s.estado == Estados.Activo
                                 orderby s.orden
                                 select new
                                 {
                                     s.id,
                                     s.nombre,
                                     s.valor,
                                     s.tiempo,
                                     s.sede,
                                     recurso = u.id,
                                     nombre_recurso = u.nombre,
                                     s.cliente,
                                     s.validaciones,
                                 }).Cast<object>().ToList();
                    }
                    else
                    {
                        lista = ContextBD.Servicios
                                .Where(s => s.estado == Estados.Activo)
                                .OrderBy(o => o.orden)
                                .Cast<object>()
                                .ToList();
                    }
                }

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay servicios registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("parametros")]
        public IActionResult ObtenerParametros([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Parametros.ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay parametros registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("clientes")]
        public IActionResult ObtenerClientes([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                List<object> lista;


                lista = ContextBD.Clientes
                        .Where(s => s.estado == Estados.Activo)
                        .Cast<object>()
                        .ToList();


                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay clientes registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("parametrosGenerales")]
        public IActionResult ObtenerParametrosGenerales()
        {
            string nombreBase = string.Empty;
            try
            {
                var lista = ContextGene.ParametrosGenerales.Where(e => e.estado == true).OrderBy(o => o.tipo).ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay parametros registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("reportes")]
        public IActionResult ObtenerReportes([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.Reportes.ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay reportes registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("metodosPago")]
        public IActionResult MetodosPago([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.MetodosPagos.ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay metodos de pago registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        /// <summary>
        /// Bebidas que se le ofrecen al cliente al agendar. Se configuran en el parámetro "Bebidas"
        /// separadas por coma (ej. "Tinto,Agua,Gaseosa"). Si el parámetro no existe o está inactivo
        /// devuelve exito = false y el front no hace la pregunta.
        /// </summary>
        [HttpGet("bebidas")]
        public IActionResult Bebidas([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var parametro = ContextBD.Parametros.FirstOrDefault(p => p.tipo == "Bebidas" && p.estado);

                var lista = (parametro?.valor ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay bebidas configuradas",
                        exito = false,
                        datos = lista
                    });
                }

                // Texto de la pregunta que muestra el front (parámetro "MensajeBebidas")
                var mensajeBebidas = ContextBD.Parametros.FirstOrDefault(p => p.tipo == "MensajeBebidas" && p.estado)?.valor;

                return Ok(new
                {
                    exito = true,
                    mensajeBebida = string.IsNullOrWhiteSpace(mensajeBebidas) ? "¿Deseas tomar alguna bebida?" : mensajeBebidas.Trim(),
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("mensajesWhatsApp")]
        public IActionResult MensajesWhatsApp([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var lista = ContextBD.MensajesWhatsApps.ToList();

                if (lista == null || lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay mensajes registrados",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpGet("promoCombos")]
        public IActionResult ObtenerPromoCombos([FromQuery] int emp)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == emp && e.estado == Estados.Activo);
                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                // Fecha actual en hora de Colombia (el servidor puede estar en UTC)
                var zonaColombia = TimeZoneInfo.FindSystemTimeZoneById(OperatingSystem.IsWindows() ? "SA Pacific Standard Time" : "America/Bogota");
                var ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaColombia);

                var lista = ContextBD.PromoCombos
                    .OrderByDescending(p => p.fechaIni)
                    .Select(p => new
                    {
                        p.id,
                        p.valor,
                        p.fechaIni,
                        p.fechaFin,
                        servicios = p.PromoCombosServicios
                            .Where(ps => ps.servicio != null)
                            .Select(ps => new
                            {
                                id = ps.servicioNavigation.id,
                                nombre = ps.servicioNavigation.nombre
                            })
                            .ToList()
                    })
                    .AsEnumerable()
                    .Select(p => new
                    {
                        p.id,
                        p.valor,
                        p.fechaIni,
                        p.fechaFin,
                        // Activo si la fecha actual está dentro del rango; una fecha vacía no limita ese extremo
                        estado = (!p.fechaIni.HasValue || p.fechaIni.Value <= ahora)
                                 && (!p.fechaFin.HasValue || p.fechaFin.Value >= ahora)
                                    ? Estados.Activo
                                    : Estados.Inactivo,
                        p.servicios
                    })
                    .ToList();

                if (lista.Count == 0)
                {
                    return Ok(new
                    {
                        mensaje = "No hay promociones combo registradas",
                        exito = false
                    });
                }

                return Ok(new
                {
                    exito = true,
                    datos = lista
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpPost("registrarPromoCombo")]
        public IActionResult CrearPromoCombo([FromBody] PromoComboDTO dto)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == dto.empresa && e.estado == Estados.Activo);

                if (empresa == null)
                {
                    return Ok(new
                    {
                        mensaje = "Empresa no encontrada o inactiva",
                        exito = false
                    });
                }

                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                var serviciosIds = (dto.Servicios ?? new List<int>())
                    .Where(s => s > 0)
                    .Distinct()
                    .ToList();

                if (!serviciosIds.Any())
                {
                    return Ok(new
                    {
                        mensaje = "Debe seleccionar al menos un servicio para el combo",
                        exito = false
                    });
                }

                if (dto.FechaIni.HasValue && dto.FechaFin.HasValue && dto.FechaFin < dto.FechaIni)
                {
                    return Ok(new
                    {
                        mensaje = "La fecha final no puede ser menor a la fecha inicial",
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var serviciosExistentes = ContextBD.Servicios
                    .Where(s => serviciosIds.Contains(s.id))
                    .Select(s => s.id)
                    .ToList();

                var serviciosNoExisten = serviciosIds.Except(serviciosExistentes).ToList();

                if (serviciosNoExisten.Any())
                {
                    return Ok(new
                    {
                        mensaje = "No existen los servicios: " + string.Join(", ", serviciosNoExisten),
                        exito = false
                    });
                }

                // El combo y sus servicios se guardan juntos en un solo SaveChanges (misma transacción)
                var nuevo = new PromoCombo
                {
                    valor = dto.Valor,
                    fechaIni = dto.FechaIni,
                    fechaFin = dto.FechaFin
                };

                foreach (var servicioId in serviciosIds)
                {
                    nuevo.PromoCombosServicios.Add(new PromoComboServicio
                    {
                        servicio = servicioId
                    });
                }

                ContextBD.PromoCombos.Add(nuevo);
                ContextBD.SaveChanges();

                return Ok(new
                {
                    mensaje = "Promoción combo registrada exitosamente",
                    exito = true,
                    promoComboId = nuevo.id
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }

        [HttpPut("editarPromoCombo")]
        public IActionResult EditarPromoCombo([FromBody] PromoComboDTO dto)
        {
            string nombreBase = string.Empty;
            try
            {
                var empresa = ContextGene.Empresas.FirstOrDefault(e => e.id == dto.empresa && e.estado == Estados.Activo);

                if (empresa == null)
                {
                    return Ok(new
                    {
                        mensaje = "Empresa no encontrada o inactiva",
                        exito = false
                    });
                }

                var resultado = ValidacionEmpresa.ValidarEmpresa(empresa);

                if (!resultado.Exito)
                {
                    return Ok(new
                    {
                        mensaje = resultado.Mensaje,
                        exito = false
                    });
                }

                var serviciosIds = (dto.Servicios ?? new List<int>())
                    .Where(s => s > 0)
                    .Distinct()
                    .ToList();

                if (!serviciosIds.Any())
                {
                    return Ok(new
                    {
                        mensaje = "Debe seleccionar al menos un servicio para el combo",
                        exito = false
                    });
                }

                if (dto.FechaIni.HasValue && dto.FechaFin.HasValue && dto.FechaFin < dto.FechaIni)
                {
                    return Ok(new
                    {
                        mensaje = "La fecha final no puede ser menor a la fecha inicial",
                        exito = false
                    });
                }

                nombreBase = empresa.conexionBD;

                var connectionTemplate = configuracion["ConnectionStrings:ConnectionFactory"];
                var connectionString = string.Format(connectionTemplate, empresa.conexionBD);

                using var ContextBD = ContextFact.Create(connectionString);

                var combo = ContextBD.PromoCombos
                    .Include(p => p.PromoCombosServicios)
                    .FirstOrDefault(p => p.id == dto.Id);

                if (combo == null)
                {
                    return Ok(new
                    {
                        mensaje = "Promoción combo no encontrada",
                        exito = false
                    });
                }

                var serviciosExistentes = ContextBD.Servicios
                    .Where(s => serviciosIds.Contains(s.id))
                    .Select(s => s.id)
                    .ToList();

                var serviciosNoExisten = serviciosIds.Except(serviciosExistentes).ToList();

                if (serviciosNoExisten.Any())
                {
                    return Ok(new
                    {
                        mensaje = "No existen los servicios: " + string.Join(", ", serviciosNoExisten),
                        exito = false
                    });
                }

                // Datos del combo
                combo.valor = dto.Valor;
                combo.fechaIni = dto.FechaIni;
                combo.fechaFin = dto.FechaFin;

                // Quitar los servicios que ya no vienen en la lista
                var serviciosQuitar = combo.PromoCombosServicios
                    .Where(ps => !ps.servicio.HasValue || !serviciosIds.Contains(ps.servicio.Value))
                    .ToList();

                ContextBD.PromoCombosServicios.RemoveRange(serviciosQuitar);

                // Adicionar los servicios nuevos (los que ya estaban se dejan igual)
                var serviciosActuales = combo.PromoCombosServicios
                    .Where(ps => ps.servicio.HasValue)
                    .Select(ps => ps.servicio.Value)
                    .ToList();

                foreach (var servicioId in serviciosIds.Except(serviciosActuales))
                {
                    combo.PromoCombosServicios.Add(new PromoComboServicio
                    {
                        servicio = servicioId
                    });
                }

                // Combo, servicios quitados y adicionados se guardan juntos (misma transacción)
                ContextBD.SaveChanges();

                return Ok(new
                {
                    mensaje = "Promoción combo actualizada exitosamente",
                    exito = true,
                    promoComboId = combo.id
                });
            }
            catch (Exception ex)
            {
                LogsCatch.GuardarError(ex, configuracion, ContextFact, nombreBase);

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error interno",
                    exito = false
                });
            }
        }
    }
}
