namespace HWLatypova.Game
{
    internal class Postmans : GameTemplate
    {
        public override string Name { get { return "почтальон"; } }
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для игры почтальоны*");
        }
    }
}
