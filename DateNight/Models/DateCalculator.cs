namespace DateNight.Models;

public class DateCalculator
{
    public String CoffeeCost { get; set; }
    public String DinnerCost { get; set; }
    public String MovieCost { get; set; }

    public String GetTotalCost()
    {
        double dblCoffee, dblDinner, dblMovie;
      if(!Double.TryParse(CoffeeCost, out dblCoffee))
      {
          if (!String.IsNullOrEmpty(CoffeeCost))
          {
              throw new Exception("Invalid Coffee Cost");
          }
          
      }

      if (!double.TryParse(DinnerCost, out dblDinner))
      {
          if (!String.IsNullOrEmpty(DinnerCost))
          {
              throw new Exception("Invalid Dinner Cost");
          }
      }

      if (!double.TryParse(MovieCost, out dblMovie))
      {
          if (!String.IsNullOrEmpty(MovieCost))
          {
              throw new Exception("Invalid Movie Cost");
          }
      }
        return (dblCoffee + dblDinner + dblMovie).ToString("C");
    }
}