using SOLIDPrinciples.DependencyInversion.Apply;
using SOLIDPrinciples.LiskovSubsitution;
using SOLIDPrinciples.LiskovSubsitution.Apply.EX01;
using SOLIDPrinciples.LiskovSubsitution.Apply.EX02;
using SOLIDPrinciples.LiskovSubsitution.Violate.EX01;
using SOLIDPrinciples.LiskovSubsitution.Violate.EX02;
using Rectangle = SOLIDPrinciples.LiskovSubsitution.Apply.EX01.Rectangle;
using Square = SOLIDPrinciples.LiskovSubsitution.Apply.EX01.Square;

namespace SOLIDPrinciples
{
    internal class Program
    {
        static void TurnOnBike(IBike bike)
        {
            bike.Speed();
            bike.MotorTurnOn();
            Console.WriteLine("=========================");
        }
        static void Main(string[] args)
        {
            #region Liskov Subsitution EX01
            //Rectangle sq = new Square();
            //sq.Width = 10;
            //sq.Hight = 5;
            //sq.GetArea(); // 5 * 5 => 25
            #endregion

            #region Liskov Subsitution EX01 Apply
            //Shape rect = new Rectangle
            //{
            //    Width = 10,
            //    Higth = 5
            //};
            //Shape squr = new Square
            //{
            //    Side = 10
            //};
            //rect.GetArea();
            //squr.GetArea();
            #endregion

            #region Liskov Subsitution EX02
            //IBike motor = new MotorBike();
            //TurnOnBike(motor);
            //IBike bike = new Bicycle();
            //TurnOnBike(bike);
            #endregion

            #region Dependency Inversion
            WeatherTracker weatherTracker = new(new Email());
            weatherTracker.SendCurrentCondition("Hot");

            WeatherTracker weatherTracker1 = new WeatherTracker(new SMS());
            weatherTracker1.SendCurrentCondition("Hot");
            #endregion

        }
    }
}
