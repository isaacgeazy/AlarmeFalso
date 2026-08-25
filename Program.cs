using System.Threading.Tasks.Dataflow;

internal class Program
{
     private static void Main(string[] args)
     {
          Console.Clear();
          Console.Write("Acurácia do teste(em %): ");
          string acuracia = Console.ReadLine();
          decimal a = Convert.ToDecimal(acuracia);
          Console.Write("Incidencia da população(em %): ");
          string positivo = Console.ReadLine();
          decimal p = Convert.ToDecimal(positivo);
          decimal mostrar = Pab(a, p);
          Console.WriteLine("Feito o teste, existe a probabilidade de " + mostrar + "% de ser um alarme falso!");

          decimal Pab(decimal a, decimal p)
          {

               decimal PbaxPa = a / 100 * p / 100;
               decimal porcentagem = PbaxPa / Pb(a, p);
               decimal acontecer = porcentagem * 100;
               decimal naoacontecer = 100 - acontecer;
               return Math.Round(naoacontecer, 1);
          }

          decimal Pb(decimal a, decimal p)
          {
               decimal Pb = (a / 100 * p / 100) + PbaNPaN(a, p);
               return Pb;
          }

          decimal PbaNPaN(decimal a, decimal p)
          {
               decimal PbaN = (100 - a) / 100;
               decimal PaN = (100 - p) / 100;
               decimal resultadoPbaNPaN = PbaN * PaN;
               return resultadoPbaNPaN;
          }
     }

}