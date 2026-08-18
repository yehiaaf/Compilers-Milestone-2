using System.Collections.Generic;

namespace Tiny_Compiler
{
    /// <summary>
    /// Drives one compilation: scanning, then parsing.
    /// </summary>
    public static class TinyCompiler
    {
        public static Scanner TinyScanner = new Scanner();
        public static Parser TinyParser = new Parser();

        /// <summary>Tokens handed to the parser (comments removed).</summary>
        public static List<Token> TokenStream = new List<Token>();

        /// <summary>Root of the parse tree produced by the last compilation.</summary>
        public static Node treeroot;

        public static void Start_Compiling(string sourceCode)
        {
            Errors.Clear();

            // ---- Phase 1: lexical analysis ----------------------------------
            TinyScanner.StartScanning(sourceCode);

            // ---- Phase 2: syntax analysis -----------------------------------
            // Comments carry no syntactic meaning, so they are filtered out of
            // the token stream exactly like white space. They are still shown in
            // the token table produced by the scanner.
            TokenStream = RemoveComments(TinyScanner.Tokens);
            treeroot = TinyParser.StartParsing(TokenStream);
        }

        private static List<Token> RemoveComments(List<Token> tokens)
        {
            List<Token> filtered = new List<Token>();

            foreach (Token token in tokens)
            {
                if (token.token_type != Token_Class.Comment)
                {
                    filtered.Add(token);
                }
            }
            return filtered;
        }
    }
}
