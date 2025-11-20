using System.Threading.Tasks;

namespace HWLatypova.Game
{
    internal class Sea : GameTemplate
    {
        public override string Name { get { return "море"; } }
        protected override void SaySpecialRules()
        {
            Console.WriteLine("*проговариваются правила для игры море*");
        }
    }
}
