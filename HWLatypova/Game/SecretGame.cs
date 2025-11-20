namespace HWLatypova.Game
{
    internal class SecretGame : GameTemplate
    {
        public override string Name { get { return "секретная игра"; } }
        protected override void Perfomance()
        {
            Console.WriteLine("*зрителю теряют сознанию от гениального хода организаторов и объявления секретной игры*");
        }
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для секртной игры*");
        }
    }
}
