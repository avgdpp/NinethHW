namespace HWLatypova.Game
{
    internal class Slide : GameTemplate
    {
        public override string Name { get { return "горка"; } }
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для игры горка*");
        }
    }
}
