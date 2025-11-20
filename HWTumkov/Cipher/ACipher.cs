using System.Text;
namespace HWTumkov.Cipher
{
    internal class ACipher : ICipher
    {
        public static void Shift(bool isEncode, StringBuilder word)
        {
            for (int i = 0; i < word.Length; i++)
            {
                uint unicodeValue = (word[i] == 'ё' || word[i] == 'Ё') ? (word[i] == 'ё')? (uint)'е' : (uint)'Е' : (uint)word[i];
                if (97 <= unicodeValue && unicodeValue <= 122)
                {
                    if (isEncode)
                    {
                        unicodeValue = unicodeValue++ == 123 ? 97 : ++unicodeValue;
                    }
                    else
                    {
                        unicodeValue = unicodeValue + 25 > 122 ? 97 + (unicodeValue + 25) - 123 : unicodeValue + 25;
                    }
                }
                else if (65 <= unicodeValue && unicodeValue <= 90)
                {
                    if (isEncode)
                    {
                        unicodeValue = unicodeValue++ == 91 ? 65 : ++unicodeValue;
                    }
                    else
                    {
                        unicodeValue = unicodeValue + 25 > 90 ? 65 + (unicodeValue + 25) - 91 : unicodeValue + 25;
                    }
                }
                else if (1040 <= unicodeValue && unicodeValue <= 1071) 
                {
                    if (isEncode)
                    {
                        unicodeValue = unicodeValue++ == 1072 ? 1040 : unicodeValue++;
                    }
                    else
                    {
                        unicodeValue = unicodeValue + 32 > 1071 ? 1040 + (unicodeValue + 31) - 1072 : unicodeValue + 31;
                    }
                }
                else if (1072 <= unicodeValue && unicodeValue <= 1103)
                {
                    if (isEncode)
                    {
                        unicodeValue = unicodeValue++ == 1104 ? 1072 : unicodeValue;
                    }
                    else
                    {
                        unicodeValue = unicodeValue + 32 > 1103 ? 1072 + (unicodeValue + 31) - 1104 : unicodeValue + 31;
                    }
                }
                word[i] = (char)unicodeValue;
            }
        }
        public static string Encode(string str)
        {
            StringBuilder word = new StringBuilder(str, str.Length);
            Shift(true, word);
            return word.ToString();
        }
        public static string Decode(string str)
        {
            StringBuilder word = new StringBuilder(str, str.Length);
            Shift(false, word);
            return word.ToString();
        }
    }
}
