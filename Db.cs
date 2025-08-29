namespace GastoDiario.DB; 

 public record Gastos 
 {
   public int Id {get; set;} 
   public string ? Name { get; set; }
 }

 public class GastoDiarioDB
 {
   private static List<Gastos> _gastos = new List<Gastos>()
   {
     new Gastos{ Id=1, Name="1kg de tortilla"},
     new Gastos{ Id=2, Name="Medio Kilo de Huevo blanco"},
     new Gastos{ Id=3, Name="Medio Kilo de cebolla"},
     new Gastos{ Id=4, Name="Un cuarto de queso manchego"}, 
     new Gastos{ Id=5, Name="Un cuarto de Jabon"}, 
     new Gastos{ Id=6, Name="Un kilo de platano"}, 
     new Gastos{ Id=7, Name="Un frasco de cafe legal de 720g"}, 
     new Gastos{ Id=8, Name="Encenderos pequeño"}, 
     new Gastos{ Id=9, Name="Un frasco de miel de 450m"}, 
     new Gastos{ Id=10, Name="Un escoba con mango de madera"} 

   };

   public static List<Gastos> GetGastos() 
   {
     return _gastos;
   } 

   public static Gastos ? GetGasto(int id) 
   {
     return _gastos.SingleOrDefault(gasto => gasto.Id == id);
   } 

   public static Gastos CreateGasto(Gastos gasto) 
   {
     _gastos.Add(gasto);
     return gasto;
   }

   public static Gastos UpdateGasto(Gastos update) 
   {
     _gastos = _gastos.Select(gasto =>
     {
       if (gasto.Id == update.Id)
       {
         gasto.Name = update.Name;
       }
       return gasto;
     }).ToList();
     return update;
   }
 
 
   public static void RemoveGasto(int id)
    {
        _gastos = _gastos.FindAll(gasto => gasto.Id != id).ToList();
    }
 }