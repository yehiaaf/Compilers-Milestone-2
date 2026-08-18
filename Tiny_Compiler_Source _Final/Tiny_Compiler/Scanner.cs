using System;
using System.Collections.Generic;

namespace Tiny_Compiler
{
    /// <summary>
    /// Every token class produced by the scanner. The names are used directly
    /// by the parser (Parser.cs) when predicting productions.
    /// </summary>
    public enum Token_Class
    {
        // ---------- Reserved keywords ----------
        Int, Float, String, Main, Read, Write, Repeat, Until,
        If, ElseIf, Else, Then, End, Return, Endl,

        // ---------- Operators ----------
        AssignOp,                                   //  :=
        PlusOp, MinusOp, MultiplyOp, DivideOp,      //  +  -  *  /
        LessThanOp, GreaterThanOp,                  //  <  >
        EqualOp, NotEqualOp,                        //  =  <>
        AndOp, OrOp,                                //  && ||

        // ---------- Symbols ----------
        Semicolon, Comma,
        LParanthesis, RParanthesis,                 //  (  )
        LCurlyBracket, RCurlyBracket,               //  {  }

        // ---------- Values ----------
        Identifier, Number, StringLiteral, Comment
    }

    /// <summary>A single lexeme together with its class and source line.</summary>
    public class Token
    {
        public string lex;
        public Token_Class token_type;
        public int line_number;

        public override string ToString()
        {
            return lex;
        }
    }

    /// <summary>
    /// Lexical analyzer for the Tiny language (Milestone 1).
    /// Scans the source character by character and produces the token stream
    /// consumed by the parser.
    /// </summary>
    public class Scanner
    {
        public List<Token> Tokens = new List<Token>();

        private readonly Dictionary<string, Token_Class> ReservedWords =
            new Dictionary<string, Token_Class>();
        private readonly Dictionary<string, Token_Class> Symbols =
            new Dictionary<string, Token_Class>();

        private int currentLine;

        public Scanner()
        {
            ReservedWords.Add("int", Token_Class.Int);
            ReservedWords.Add("float", Token_Class.Float);
            ReservedWords.Add("string", Token_Class.String);
            ReservedWords.Add("main", Token_Class.Main);
            ReservedWords.Add("read", Token_Class.Read);
            ReservedWords.Add("write", Token_Class.Write);
            ReservedWords.Add("repeat", Token_Class.Repeat);
            ReservedWords.Add("until", Token_Class.Until);
            ReservedWords.Add("if", Token_Class.If);
            ReservedWords.Add("elseif", Token_Class.ElseIf);
            ReservedWords.Add("else", Token_Class.Else);
            ReservedWords.Add("then", Token_Class.Then);
            ReservedWords.Add("end", Token_Class.End);
            ReservedWords.Add("return", Token_Class.Return);
            ReservedWords.Add("endl", Token_Class.Endl);

            Symbols.Add("+", Token_Class.PlusOp);
            Symbols.Add("-", Token_Class.MinusOp);
            Symbols.Add("*", Token_Class.MultiplyOp);
            Symbols.Add("/", Token_Class.DivideOp);
            Symbols.Add(";", Token_Class.Semicolon);
            Symbols.Add(",", Token_Class.Comma);
            Symbols.Add("(", Token_Class.LParanthesis);
            Symbols.Add(")", Token_Class.RParanthesis);
            Symbols.Add("{", Token_Class.LCurlyBracket);
            Symbols.Add("}", Token_Class.RCurlyBracket);
        }

        /// <summary>Entry point: turns the source code into <see cref="Tokens"/>.</summary>
        public void StartScanning(string sourceCode)
        {
            Tokens.Clear();
            currentLine = 1;

            int i = 0;
            while (i < sourceCode.Length)
            {
                char currentChar = sourceCode[i];

                if (currentChar == '\n')
                {
                    currentLine++;
                    i++;
                }
                else if (char.IsWhiteSpace(currentChar))
                {
                    i++;
                }
                else if (char.IsLetter(currentChar))
                {
                    i = ScanWord(sourceCode, i);
                }
                else if (char.IsDigit(currentChar))
                {
                    i = ScanNumber(sourceCode, i);
                }
                else if (currentChar == '"')
                {
                    i = ScanStringLiteral(sourceCode, i);
                }
                else if (currentChar == '/' && Peek(sourceCode, i + 1) == '*')
                {
                    i = ScanComment(sourceCode, i);
                }
                else
                {
                    i = ScanOperatorOrSymbol(sourceCode, i);
                }
            }
        }

        // ------------------------------------------------------------------
        //  DFA: Identifier / Reserved keyword     letter (letter | digit)*
        // ------------------------------------------------------------------
        private int ScanWord(string source, int i)
        {
            int start = i;
            while (i < source.Length &&
                  char.IsLetterOrDigit(source[i]))
            {
                i++;
            }

            string lexeme = source.Substring(start, i - start);
            Token_Class keyword;

            if (ReservedWords.TryGetValue(lexeme.ToLower(), out keyword))
            {
                AddToken(lexeme, keyword);
            }
            else
            {
                AddToken(lexeme, Token_Class.Identifier);
            }
            return i;
        }

        // ------------------------------------------------------------------
        //  DFA: Number                            digit+ ( . digit+ )?
        // ------------------------------------------------------------------
        private int ScanNumber(string source, int i)
        {
            int start = i;
            bool seenDot = false;
            bool malformed = false;

            while (i < source.Length &&
                  (char.IsDigit(source[i]) || source[i] == '.' || char.IsLetter(source[i])))
            {
                if (source[i] == '.')
                {
                    if (seenDot)
                    {
                        malformed = true;   // e.g. 1.2.3
                    }
                    seenDot = true;
                }
                else if (char.IsLetter(source[i]))
                {
                    malformed = true;       // e.g. 12abc
                }
                i++;
            }

            string lexeme = source.Substring(start, i - start);

            if (malformed || lexeme.EndsWith("."))
            {
                Errors.AddLexicalError(currentLine, "\"" + lexeme + "\" is not a valid number");
            }
            else
            {
                AddToken(lexeme, Token_Class.Number);
            }
            return i;
        }

        // ------------------------------------------------------------------
        //  DFA: String literal                    " (letter | digit | ...)* "
        // ------------------------------------------------------------------
        private int ScanStringLiteral(string source, int i)
        {
            int start = i;
            int startLine = currentLine;
            i++;                                    // consume the opening quote

            while (i < source.Length && source[i] != '"' && source[i] != '\n')
            {
                i++;
            }

            if (i >= source.Length || source[i] == '\n')
            {
                Errors.AddLexicalError(startLine, "string literal is not closed with a double quote");
                return i;
            }

            i++;                                    // consume the closing quote
            AddToken(source.Substring(start, i - start), Token_Class.StringLiteral);
            return i;
        }

        // ------------------------------------------------------------------
        //  DFA: Comment                           /* any character */
        //  Comments are recognised so that they appear in the token table,
        //  but the parser treats them as white space (see Tiny_Compiler.cs).
        // ------------------------------------------------------------------
        private int ScanComment(string source, int i)
        {
            int start = i;
            int startLine = currentLine;
            i += 2;                                 // consume "/*"

            while (i < source.Length && !(source[i] == '*' && Peek(source, i + 1) == '/'))
            {
                if (source[i] == '\n')
                {
                    currentLine++;
                }
                i++;
            }

            if (i >= source.Length)
            {
                Errors.AddLexicalError(startLine, "comment is not closed with */");
                return i;
            }

            i += 2;                                 // consume "*/"
            AddTokenAtLine(source.Substring(start, i - start), Token_Class.Comment, startLine);
            return i;
        }

        // ------------------------------------------------------------------
        //  DFA: operators and single character symbols
        // ------------------------------------------------------------------
        private int ScanOperatorOrSymbol(string source, int i)
        {
            char currentChar = source[i];
            char nextChar = Peek(source, i + 1);

            switch (currentChar)
            {
                case ':':
                    if (nextChar == '=')
                    {
                        AddToken(":=", Token_Class.AssignOp);
                        return i + 2;
                    }
                    Errors.AddLexicalError(currentLine, "\":\" must be followed by \"=\" (assignment is \":=\")");
                    return i + 1;

                case '<':
                    if (nextChar == '>')
                    {
                        AddToken("<>", Token_Class.NotEqualOp);
                        return i + 2;
                    }
                    AddToken("<", Token_Class.LessThanOp);
                    return i + 1;

                case '>':
                    AddToken(">", Token_Class.GreaterThanOp);
                    return i + 1;

                case '=':
                    AddToken("=", Token_Class.EqualOp);
                    return i + 1;

                case '&':
                    if (nextChar == '&')
                    {
                        AddToken("&&", Token_Class.AndOp);
                        return i + 2;
                    }
                    Errors.AddLexicalError(currentLine, "the AND operator is written \"&&\"");
                    return i + 1;

                case '|':
                    if (nextChar == '|')
                    {
                        AddToken("||", Token_Class.OrOp);
                        return i + 2;
                    }
                    Errors.AddLexicalError(currentLine, "the OR operator is written \"||\"");
                    return i + 1;

                default:
                    string lexeme = currentChar.ToString();
                    Token_Class symbol;
                    if (Symbols.TryGetValue(lexeme, out symbol))
                    {
                        AddToken(lexeme, symbol);
                    }
                    else
                    {
                        Errors.AddLexicalError(currentLine, "unrecognised character \"" + lexeme + "\"");
                    }
                    return i + 1;
            }
        }

        // ------------------------------------------------------------------
        //  Helpers
        // ------------------------------------------------------------------
        private static char Peek(string source, int index)
        {
            return index < source.Length ? source[index] : '\0';
        }

        private void AddToken(string lexeme, Token_Class tokenClass)
        {
            AddTokenAtLine(lexeme, tokenClass, currentLine);
        }

        private void AddTokenAtLine(string lexeme, Token_Class tokenClass, int line)
        {
            Token token = new Token();
            token.lex = lexeme;
            token.token_type = tokenClass;
            token.line_number = line;
            Tokens.Add(token);
        }

        /// <summary>Readable text of a token class, used in parser error messages.</summary>
        public static string TokenText(Token_Class tokenClass)
        {
            switch (tokenClass)
            {
                case Token_Class.AssignOp: return ":=";
                case Token_Class.PlusOp: return "+";
                case Token_Class.MinusOp: return "-";
                case Token_Class.MultiplyOp: return "*";
                case Token_Class.DivideOp: return "/";
                case Token_Class.LessThanOp: return "<";
                case Token_Class.GreaterThanOp: return ">";
                case Token_Class.EqualOp: return "=";
                case Token_Class.NotEqualOp: return "<>";
                case Token_Class.AndOp: return "&&";
                case Token_Class.OrOp: return "||";
                case Token_Class.Semicolon: return ";";
                case Token_Class.Comma: return ",";
                case Token_Class.LParanthesis: return "(";
                case Token_Class.RParanthesis: return ")";
                case Token_Class.LCurlyBracket: return "{";
                case Token_Class.RCurlyBracket: return "}";
                case Token_Class.Identifier: return "identifier";
                case Token_Class.Number: return "number";
                case Token_Class.StringLiteral: return "string literal";
                case Token_Class.Comment: return "comment";
                default: return tokenClass.ToString().ToLower();
            }
        }
    }
}
