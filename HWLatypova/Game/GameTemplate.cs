using System.Runtime.InteropServices.Marshalling;

namespace HWLatypova.Game
{
    abstract internal class GameTemplate
    {
        public abstract string Name { get; }
        public void StartGame()
        {
            
            Perfomance();
            SayCommonRules();
            SaySpecialRules();
        }

        protected virtual void Perfomance()
        {
            Console.WriteLine("*зрители в очередной раз приветствуют участников*");
        }
        protected void SayCommonRules() 
        {
            Console.WriteLine("*Проговариются общие правила*");
        }
        protected abstract void SaySpecialRules();
    }
}
