using System.Collections.Generic;

namespace Tiny_Compiler
{
    /// <summary>
    /// Central collector for every diagnostic produced by the compiler,
    /// so that the scanner and the parser report errors in one uniform format.
    /// </summary>
    public static class Errors
    {
        public static List<string> Error_List = new List<string>();

        public static void AddLexicalError(int lineNumber, string message)
        {
            Error_List.Add(string.Format("Lexical Error  (line {0}): {1}\r\n", lineNumber, message));
        }

        public static void AddSyntaxError(int lineNumber, string message)
        {
            Error_List.Add(string.Format("Syntax Error   (line {0}): {1}\r\n", lineNumber, message));
        }

        /// <summary>Error raised when the parser reaches the end of the token stream.</summary>
        public static void AddSyntaxErrorAtEnd(string message)
        {
            Error_List.Add(string.Format("Syntax Error   (end of file): {0}\r\n", message));
        }

        public static void Clear()
        {
            Error_List.Clear();
        }
    }
}
