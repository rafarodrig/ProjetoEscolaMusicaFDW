// Utils/StringExtensions.cs

using System.Globalization;

namespace EscolaMusica.Utils
{
    public static class StringExtensions
    {
        /// <summary>
        /// Converte uma string para o formato Title Case (Primeira letra de cada palavra maiúscula).
        /// </summary>
        public static string CapitalizarNome(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            // Define a cultura (pt-BR é bom para nomes em português)
            TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;

            // 1. Converte para minúsculo para padronizar
            string lowerCase = input.ToLower();

            // 2. Aplica o Title Case
            return textInfo.ToTitleCase(lowerCase);
        }

        public static string CapitalizarPrimeiraLetra(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            // Converte toda a string para minúsculo
            string lowerCase = input.ToLower();

            // Retorna a primeira letra em maiúsculo + o restante da string
            return char.ToUpper(lowerCase[0]) + lowerCase.Substring(1);
        }
    }

}