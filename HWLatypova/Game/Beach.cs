namespace HWLatypova.Game
{
    internal class Beach : GameTemplate
    {
        public override string Name { get { return "пляж"; } }
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для игр пляж*");
        }
    }
}
