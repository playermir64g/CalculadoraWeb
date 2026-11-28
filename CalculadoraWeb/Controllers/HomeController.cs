using Microsoft.AspNetCore.Mvc;
using CalculadoraWeb.Models;

namespace CalculadoraWeb.Controllers
{
    public class HomeController : Controller
    {
        // aqui guardo el historial
        static List<string> historial = new List<string>();

        public IActionResult Index()
        {
            ViewBag.Historial = historial;
            return View();
        }

        [HttpPost]
        public IActionResult Calcular(Calculadora calc, string operacion)
        {
            double resultado = 0;
            string hora = DateTime.Now.ToString("HH:mm:ss");

            if (operacion == "suma")
            {
                resultado = calc.Sumar();
                historial.Add(hora + " -> " + calc.Numero1 + " + " + calc.Numero2 + " = " + resultado);
            }

            if (operacion == "resta")
            {
                resultado = calc.Restar();
                historial.Add(hora + " -> " + calc.Numero1 + " - " + calc.Numero2 + " = " + resultado);
            }

            if (operacion == "multiplicacion")
            {
                resultado = calc.Multiplicar();
                historial.Add(hora + " -> " + calc.Numero1 + " x " + calc.Numero2 + " = " + resultado);
            }

            if (operacion == "division")
            {
                // si el numero 2 es cero mostramos el mensaje y ya
                if (calc.Numero2 == 0)
                {
                    ViewBag.Mensaje = "No se puede dividir entre cero.";
                    ViewBag.Historial = historial;
                    return View("Index", calc);
                }

                resultado = calc.Dividir();
                historial.Add(hora + " -> " + calc.Numero1 + " / " + calc.Numero2 + " = " + resultado);
            }

            ViewBag.Resultado = resultado;
            ViewBag.Historial = historial;
            return View("Index", calc);
        }

        // boton AC
        public IActionResult AC()
        {
            historial.Clear();
            return RedirectToAction("Index");
        }

        // boton exportar csv
        public IActionResult ExportarCsv()
        {
            string csv = "Historial\n";

            foreach (string linea in historial)
            {
                csv = csv + "\"" + linea + "\"\n";
            }

            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", "historial.csv");
        }
    }
}