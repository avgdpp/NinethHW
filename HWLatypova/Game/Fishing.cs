namespace HWLatypova.Game
{
    internal class Fishing : GameTemplate
    {
        public override string Name { get { return "рыбалка"; } }
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для игры рыбалка*");
        }
    }
}
