using System.Text;
namespace HWTumkov.Cipher
{
    internal class BCipher : ICipher
    {
        public static void Shift(StringBuilder word)
        {
            for (int i = 0; i < word.Length; i++)
            {
                uint unicodeValue = (word[i] == 'ё' || word[i] == 'Ё') ? (word[i] == 'ё') ? (uint)'е' : (uint)'Е' : (uint)word[i];
                if (97 <= unicodeValue && unicodeValue <= 122)
                {
                    unicodeValue = 122 - (unicodeValue - 97);
                }
                else if (65 <= unicodeValue && unicodeValue <= 90)
                {
                    unicodeValue = 90 - (unicodeValue - 65);
                }
                else if (1040 <= unicodeValue && unicodeValue <= 1071)
                {
                    unicodeValue = 1071 - (unicodeValue - 1040);
                }
                else if (1072 <= unicodeValue && unicodeValue <= 1103)
                {
                    unicodeValue = 1103 - (unicodeValue - 1072);
                }
                word[i] = (char)unicodeValue;
            }
        }
        public static string Encode(string str)
        {
            StringBuilder word = new StringBuilder(str, str.Length);
            Shift(word);
            return word.ToString();
        }
    }
}
