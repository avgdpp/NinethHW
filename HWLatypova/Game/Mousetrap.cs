namespace HWLatypova.Game
{
    internal class Mousetrap : GameTemplate
    {
        public override string Name { get { return "мышеловка"; } }        
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для игры мышеловка*");
        }
    }
}
