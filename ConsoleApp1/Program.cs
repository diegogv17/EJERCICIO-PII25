using ConsoleApp1.ejercicios;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Ejercicios de la pagina 1 ===");
        Empleado emp = new Empleado("Diego", 5000);
        Console.WriteLine($"{emp.nombre}, {emp.Salarios}");

        CuentaBancaria cuenta = new CuentaBancaria(1000, 500);
        cuenta.MostrarSaldo();
        cuenta.Retirar(200);
        cuenta.MostrarSaldo();

        Vehiculo veh = new Vehiculo();
        veh.Encender();
        veh.Apagar();

        Console.WriteLine("\n=== Ejercicios de la pagina 2 ===");
        Gerente gerente = new Gerente("Ana", 8000);
        gerente.TomarDecision();

        Desarrollador dev = new Desarrollador("Luis", 6000);
        dev.Programar();

        Auto auto = new Auto();
        auto.EncenderRadio();

        Motocicleta moto = new Motocicleta();
        moto.HacerCaballito();

        CuentaAhorro ahorro = new CuentaAhorro(1000);
        ahorro.CalcularIntereses();

        CuentaCorriente corriente = new CuentaCorriente(2000);
        corriente.CalcularIntereses();

        Console.WriteLine("\n=== Ejercicios de la pagina 3 ===");
        List<Notificacion> notificaciones = new List<Notificacion> { new NotificacionEmail(), new NotificacionSMS(), new NotificacionPush() };
        notificaciones.ForEach(n => n.Enviar());

        List<ComandoVoz> comandos = new List<ComandoVoz> { new EncenderLuces(), new ReproducirMusica(), new MostrarClima() };
        comandos.ForEach(c => c.Ejecutar());

        List<Pago> pagos = new List<Pago> { new PagoConTarjeta(), new PagoConEfectivo(), new PagoConTransferencia() };
        pagos.ForEach(p => p.ProcesarPago());

        Console.WriteLine("\n=== Ejercicios de la pagina 4 ===");
        List<ArchivoMultimedia> archivos = new List<ArchivoMultimedia> { new Video(), new Cancion(), new AudioLibro() };
        archivos.ForEach(a => a.Reproducir());

        List<IValidador> validadores = new List<IValidador> { new ValidadorEmail(), new ValidadorTelefono(), new ValidadorDPI() };
        Console.WriteLine($"Email válido: {validadores[0].EsValido("test@email.com")}");
        Console.WriteLine($"Teléfono válido: {validadores[1].EsValido("12345678")}");
        Console.WriteLine($"DPI válido: {validadores[2].EsValido("1234567890123")}");

        List<DispositivoSalida> dispositivos = new List<DispositivoSalida> { new Pantalla(), new Proyector(), new Impresora() };
        dispositivos.ForEach(d => d.MostrarMensaje("Hola Mundo!"));
    }
}






