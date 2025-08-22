using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.ejercicios
{
    internal class Empleado
    {
        private string Nombre;
        private double Salario;

        public Empleado(string nombre, double salario)
        {
            Nombre = nombre;
            Salario = salario;
        }

        public string nombre
        {
            get { return Nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("El nombre no puede estar en blanco.");
                    Nombre = value;
                }


            }
        }

        public double Salarios
        {
            get { return Salario; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("El salario no puede ser negativo.");
                Salario = value;
            }
        }

    }


    class CuentaBancaria
    {
        private double saldo;
        private double limiteDiario;

        public double Saldo
        {
            get { return saldo; }
            private set { saldo = value; }
        }

        public double LimiteDiario
        {
            get { return limiteDiario; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("El límite diario no puede ser negativo.");
                limiteDiario = value;
            }
        }

        public CuentaBancaria(double saldoInicial, double limiteDiario)
        {
            Saldo = saldoInicial;
            LimiteDiario = limiteDiario;
        }

        public void Retirar(double cantidad)
        {
            if (cantidad > LimiteDiario)
            {
                Console.WriteLine("Excede el límite diario de retiro.");
            }
            else if (cantidad > Saldo)
            {
                Console.WriteLine("Saldo insuficiente.");
            }
            else
            {
                Saldo -= cantidad;
                Console.WriteLine($"Has retirado {cantidad}. Saldo restante: {Saldo}");
            }
        }

        public void MostrarSaldo()
        {
            Console.WriteLine($"Saldo actual: {Saldo}");
        }
    }
    class Vehiculo
    {
        private bool encendido;

        public bool Encendido
        {
            get { return encendido; }
            private set { encendido = value; }
        }

        public void Encender()
        {
            Encendido = true;
            Console.WriteLine("El vehículo está encendido.");
        }

        public void Apagar()
        {
            Encendido = false;
            Console.WriteLine("El vehículo está apagado.");
        }
    }

    //ejercicio 1 pagina 2
    class Gerente : Empleado
    {
        public Gerente(string nombre, double salario) : base(nombre, salario) { }

        public void TomarDecision()
        {
            Console.WriteLine("Gerente tomando decisión...");
        }
    }

    class Desarrollador : Empleado
    {
        public Desarrollador(string nombre, double salario) : base(nombre, salario) { }

        public void Programar()
        {
            Console.WriteLine("Desarrollador programando...");
        }
    }
    //Ejercicio 2 de la pagina 2
    class Auto : Vehiculo
    {
        public void EncenderRadio()
        {
            Console.WriteLine("Radio del auto encendida.");
        }
    }

    class Motocicleta : Vehiculo
    {
        public void HacerCaballito()
        {
            Console.WriteLine("Motocicleta haciendo caballito!");
        }
    }
    //Ejercicio 3 de la pagina 2
    class Cuenta
    {
        protected double Saldo;

        public Cuenta(double saldoInicial) { Saldo = saldoInicial; }

        public void Depositar(double cantidad)
        {
            Saldo += cantidad;
            Console.WriteLine($"Depositado {cantidad}. Saldo: {Saldo}");
        }

        public virtual void CalcularIntereses() { }
    }

    class CuentaAhorro : Cuenta
    {
        public CuentaAhorro(double saldoInicial) : base(saldoInicial) { }

        public override void CalcularIntereses()
        {
            Console.WriteLine($"Intereses CuentaAhorro: {Saldo * 0.03}");
        }
    }

    class CuentaCorriente : Cuenta
    {
        public CuentaCorriente(double saldoInicial) : base(saldoInicial) { }

        public override void CalcularIntereses()
        {
            Console.WriteLine($"Intereses CuentaCorriente: {Saldo * 0.01}");
        }
    }

    //Ejercicio 1 de la pagina 3 
    abstract class Notificacion
    {
        public abstract void Enviar();
    }

    class NotificacionEmail : Notificacion
    {
        public override void Enviar() => Console.WriteLine("Enviando correo electrónico...");
    }

    class NotificacionSMS : Notificacion
    {
        public override void Enviar() => Console.WriteLine("Enviando SMS...");
    }

    class NotificacionPush : Notificacion
    {
        public override void Enviar() => Console.WriteLine("Enviando notificación push...");
    }

    //ejercicio 2 de la pagina 3
    abstract class ComandoVoz
    {
        public abstract void Ejecutar();
    }

    class EncenderLuces : ComandoVoz
    {
        public override void Ejecutar() => Console.WriteLine("Encendiendo luces...");
    }

    class ReproducirMusica : ComandoVoz
    {
        public override void Ejecutar() => Console.WriteLine("Reproduciendo música...");
    }

    class MostrarClima : ComandoVoz
    {
        public override void Ejecutar() => Console.WriteLine("Mostrando clima...");
    }

    //ejercicio 3 de la pagina 3
    abstract class Pago
    {
        public abstract void ProcesarPago();
    }

    class PagoConTarjeta : Pago
    {
        public override void ProcesarPago() => Console.WriteLine("Procesando pago con tarjeta...");
    }

    class PagoConEfectivo : Pago
    {
        public override void ProcesarPago() => Console.WriteLine("Recibiendo efectivo...");
    }

    class PagoConTransferencia : Pago
    {
        public override void ProcesarPago() => Console.WriteLine("Iniciando transferencia bancaria...");
    }
    //Ejercicio 1 de la pagina 4
    abstract class ArchivoMultimedia
    {
        public abstract void Reproducir();
    }

    class Video : ArchivoMultimedia
    {
        public override void Reproducir() => Console.WriteLine("Reproduciendo video...");
    }

    class Cancion : ArchivoMultimedia
    {
        public override void Reproducir() => Console.WriteLine("Reproduciendo canción...");
    }

    class AudioLibro : ArchivoMultimedia
    {
        public override void Reproducir() => Console.WriteLine("Reproduciendo audiolibro...");
    }
    //Ejercicio 2 de la pagina 4
    interface IValidador
    {
        bool EsValido(string dato);
    }

    class ValidadorEmail : IValidador
    {
        public bool EsValido(string dato) => dato.Contains("@");
    }

    class ValidadorTelefono : IValidador
    {
        public bool EsValido(string dato) => dato.Length == 8;
    }

    class ValidadorDPI : IValidador
    {
        public bool EsValido(string dato) => dato.Length == 13;
    }
    //ejercicio 3 de la pagina 4
    abstract class DispositivoSalida
    {
        public abstract void MostrarMensaje(string mensaje);
    }

    class Pantalla : DispositivoSalida
    {
        public override void MostrarMensaje(string mensaje) => Console.WriteLine(mensaje);
    }

    class Proyector : DispositivoSalida
    {
        public override void MostrarMensaje(string mensaje) => Console.WriteLine($"Lanzando proyección: {mensaje}");
    }

    class Impresora : DispositivoSalida
    {
        public override void MostrarMensaje(string mensaje) => Console.WriteLine($"Imprimiendo mensaje: {mensaje}");
    }

}
