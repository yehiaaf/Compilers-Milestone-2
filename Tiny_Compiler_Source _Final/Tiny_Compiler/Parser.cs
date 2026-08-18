using System.Collections.Generic;
using System.Windows.Forms;

namespace Tiny_Compiler
{
    /// <summary>A single node of the parse (derivation) tree.</summary>
    public class Node
    {
        public string Name;
        public List<Node> Children = new List<Node>();

        public Node(string name)
        {
            Name = name;
        }

        /// <summary>Adds a child, ignoring the null returned by a failed match.</summary>
        public void Add(Node child)
        {
            if (child != null)
            {
                Children.Add(child);
            }
        }
    }

    /// <summary>
    /// Top-down predictive (recursive descent) parser for the Tiny language.
    ///
    /// The grammar it implements is the LL(1) grammar of Milestone 2, obtained
    /// after eliminating left recursion and applying left factoring. Every
    /// non-terminal is implemented by exactly one method, and the production
    /// each method implements is quoted in the comment above it.
    ///
    /// Productions of the form  X -> a X | epsilon  (tail recursion introduced
    /// by the elimination of left recursion) are implemented as while-loops,
    /// which is the standard iterative form of tail recursion and keeps the
    /// parse tree flat and readable.
    /// </summary>
    public class Parser
    {
        private List<Token> TokenStream = new List<Token>();
        private int InputPointer;

        public Node root;

        /// <summary>Number of syntax errors produced by the last run.</summary>
        public int ErrorCount;

        // ==================================================================
        //  Entry point
        // ==================================================================
        public Node StartParsing(List<Token> tokenStream)
        {
            TokenStream = tokenStream;
            InputPointer = 0;
            ErrorCount = 0;

            root = Program();

            if (InputPointer < TokenStream.Count)
            {
                SyntaxError("unexpected \"" + CurrentLexeme() +
                            "\" after the end of the main function");
            }
            return root;
        }

        // ==================================================================
        //  1. Program / functions
        // ==================================================================

        /// <summary>
        /// Program      -> Datatype Program_Tail
        /// Program_Tail -> main ( ) Function_Body
        ///               | identifier ( Parameter_List_Opt ) Function_Body Program
        ///
        /// The two alternatives are predicted by the token that follows the
        /// datatype: "main" starts the main function, an identifier starts an
        /// ordinary function. The tail recursion on Program is written as a loop.
        /// </summary>
        private Node Program()
        {
            Node program = new Node("Program");

            while (CurrentIsDatatype() && CheckAhead(1, Token_Class.Identifier))
            {
                int positionBefore = InputPointer;
                program.Add(Function_Statement());

                if (InputPointer == positionBefore)
                {
                    break;                       // no progress: stop instead of looping
                }
            }

            program.Add(Main_Function());
            return program;
        }

        /// <summary>Function_Statement -> Function_Declaration Function_Body</summary>
        private Node Function_Statement()
        {
            Node node = new Node("Function_Statement");
            node.Add(Function_Declaration());
            node.Add(Function_Body());
            return node;
        }

        /// <summary>Function_Declaration -> Datatype identifier ( Parameter_List_Opt )</summary>
        private Node Function_Declaration()
        {
            Node node = new Node("Function_Declaration");
            node.Add(Datatype());
            node.Add(Match(Token_Class.Identifier));
            node.Add(Match(Token_Class.LParanthesis));
            node.Add(Parameter_List_Opt());
            node.Add(Match(Token_Class.RParanthesis));
            return node;
        }

        /// <summary>
        /// Parameter_List_Opt -> Parameter_List | epsilon
        /// Parameter_List     -> Parameter More_Parameters
        /// More_Parameters    -> , Parameter More_Parameters | epsilon
        /// </summary>
        private Node Parameter_List_Opt()
        {
            if (!CurrentIsDatatype())
            {
                return null;                     // epsilon
            }

            Node node = new Node("Parameter_List");
            node.Add(Parameter());

            while (Check(Token_Class.Comma))
            {
                node.Add(Match(Token_Class.Comma));
                node.Add(Parameter());
            }
            return node;
        }

        /// <summary>Parameter -> Datatype identifier</summary>
        private Node Parameter()
        {
            Node node = new Node("Parameter");
            node.Add(Datatype());
            node.Add(Match(Token_Class.Identifier));
            return node;
        }

        /// <summary>Main_Function -> Datatype main ( ) Function_Body</summary>
        private Node Main_Function()
        {
            Node node = new Node("Main_Function");
            node.Add(Datatype());
            node.Add(Match(Token_Class.Main));
            node.Add(Match(Token_Class.LParanthesis));
            node.Add(Match(Token_Class.RParanthesis));
            node.Add(Function_Body());
            return node;
        }

        /// <summary>Function_Body -> { Statement_List Return_Statement }</summary>
        private Node Function_Body()
        {
            Node node = new Node("Function_Body");
            node.Add(Match(Token_Class.LCurlyBracket));
            node.Add(Statement_List());
            node.Add(Return_Statement());
            node.Add(Match(Token_Class.RCurlyBracket));
            return node;
        }

        // ==================================================================
        //  2. Statements
        // ==================================================================

        /// <summary>Statement_List -> Statement Statement_List | epsilon</summary>
        private Node Statement_List()
        {
            Node node = new Node("Statement_List");

            while (IsStatementStart())
            {
                int positionBefore = InputPointer;
                node.Add(Statement());

                if (InputPointer == positionBefore)
                {
                    InputPointer++;              // guarantees progress on a bad token
                }
            }

            return node.Children.Count > 0 ? node : null;   // epsilon
        }

        /// <summary>
        /// Statement       -> Declaration_Statement | Read_Statement | Write_Statement
        ///                  | If_Statement | Repeat_Statement | identifier Statement_Tail
        /// Statement_Tail  -> := Expression ; | ( Argument_List_Opt ) ;
        /// </summary>
        private Node Statement()
        {
            Node node = new Node("Statement");

            if (CurrentIsDatatype())
            {
                node.Add(Declaration_Statement());
            }
            else if (Check(Token_Class.Read))
            {
                node.Add(Read_Statement());
            }
            else if (Check(Token_Class.Write))
            {
                node.Add(Write_Statement());
            }
            else if (Check(Token_Class.If))
            {
                node.Add(If_Statement());
            }
            else if (Check(Token_Class.Repeat))
            {
                node.Add(Repeat_Statement());
            }
            else if (Check(Token_Class.Identifier))
            {
                // Statement_Tail: "(" predicts a call statement, ":=" an assignment
                if (CheckAhead(1, Token_Class.LParanthesis))
                {
                    node.Add(Call_Statement());
                }
                else
                {
                    node.Add(Assignment_Statement());
                }
            }
            else
            {
                SyntaxError("\"" + CurrentLexeme() + "\" cannot start a statement");
                InputPointer++;                  // discard the offending token
                SkipToStatementBoundary();       // panic-mode recovery
                return null;
            }

            return node;
        }

        /// <summary>
        /// Declaration_Statement -> Datatype Declaration_List ;
        /// Declaration_List      -> Declaration_Item More_Declarations
        /// More_Declarations     -> , Declaration_Item More_Declarations | epsilon
        /// </summary>
        private Node Declaration_Statement()
        {
            Node node = new Node("Declaration_Statement");
            node.Add(Datatype());

            Node list = new Node("Declaration_List");
            list.Add(Declaration_Item());

            while (Check(Token_Class.Comma))
            {
                list.Add(Match(Token_Class.Comma));
                list.Add(Declaration_Item());
            }

            node.Add(list);
            node.Add(Match(Token_Class.Semicolon));
            return node;
        }

        /// <summary>
        /// Declaration_Item   -> identifier Initialization_Opt
        /// Initialization_Opt -> := Expression | epsilon
        /// </summary>
        private Node Declaration_Item()
        {
            Node node = new Node("Declaration_Item");
            node.Add(Match(Token_Class.Identifier));

            if (Check(Token_Class.AssignOp))
            {
                node.Add(Match(Token_Class.AssignOp));
                node.Add(Expression());
            }
            return node;
        }

        /// <summary>Assignment_Statement -> identifier := Expression ;</summary>
        private Node Assignment_Statement()
        {
            Node node = new Node("Assignment_Statement");
            node.Add(Match(Token_Class.Identifier));
            node.Add(Match(Token_Class.AssignOp));
            node.Add(Expression());
            node.Add(Match(Token_Class.Semicolon));
            return node;
        }

        /// <summary>Call_Statement -> identifier ( Argument_List_Opt ) ;</summary>
        private Node Call_Statement()
        {
            Node node = new Node("Call_Statement");
            node.Add(Match(Token_Class.Identifier));
            node.Add(Match(Token_Class.LParanthesis));
            node.Add(Argument_List_Opt());
            node.Add(Match(Token_Class.RParanthesis));
            node.Add(Match(Token_Class.Semicolon));
            return node;
        }

        /// <summary>Read_Statement -> read identifier ;</summary>
        private Node Read_Statement()
        {
            Node node = new Node("Read_Statement");
            node.Add(Match(Token_Class.Read));
            node.Add(Match(Token_Class.Identifier));
            node.Add(Match(Token_Class.Semicolon));
            return node;
        }

        /// <summary>
        /// Write_Statement -> write Write_Value ;
        /// Write_Value     -> endl | Expression
        /// </summary>
        private Node Write_Statement()
        {
            Node node = new Node("Write_Statement");
            node.Add(Match(Token_Class.Write));

            if (Check(Token_Class.Endl))
            {
                node.Add(Match(Token_Class.Endl));
            }
            else
            {
                node.Add(Expression());
            }

            node.Add(Match(Token_Class.Semicolon));
            return node;
        }

        /// <summary>Return_Statement -> return Expression ;</summary>
        private Node Return_Statement()
        {
            Node node = new Node("Return_Statement");
            node.Add(Match(Token_Class.Return));
            node.Add(Expression());
            node.Add(Match(Token_Class.Semicolon));
            return node;
        }

        /// <summary>If_Statement -> if Condition_Statement then Statement_List Else_Part</summary>
        private Node If_Statement()
        {
            Node node = new Node("If_Statement");
            node.Add(Match(Token_Class.If));
            node.Add(Condition_Statement());
            node.Add(Match(Token_Class.Then));
            node.Add(Statement_List());
            node.Add(Else_Part());
            return node;
        }

        /// <summary>
        /// Else_Part -> elseif Condition_Statement then Statement_List Else_Part
        ///            | else Statement_List end
        ///            | end
        /// </summary>
        private Node Else_Part()
        {
            Node node = new Node("Else_Part");

            if (Check(Token_Class.ElseIf))
            {
                node.Add(Match(Token_Class.ElseIf));
                node.Add(Condition_Statement());
                node.Add(Match(Token_Class.Then));
                node.Add(Statement_List());
                node.Add(Else_Part());
            }
            else if (Check(Token_Class.Else))
            {
                node.Add(Match(Token_Class.Else));
                node.Add(Statement_List());
                node.Add(Match(Token_Class.End));
            }
            else
            {
                node.Add(Match(Token_Class.End));
            }
            return node;
        }

        /// <summary>Repeat_Statement -> repeat Statement_List until Condition_Statement</summary>
        private Node Repeat_Statement()
        {
            Node node = new Node("Repeat_Statement");
            node.Add(Match(Token_Class.Repeat));
            node.Add(Statement_List());
            node.Add(Match(Token_Class.Until));
            node.Add(Condition_Statement());
            return node;
        }

        // ==================================================================
        //  3. Conditions
        // ==================================================================

        /// <summary>
        /// Condition_Statement -> Condition Condition_Tail
        /// Condition_Tail      -> Boolean_Operator Condition Condition_Tail | epsilon
        /// </summary>
        private Node Condition_Statement()
        {
            Node node = new Node("Condition_Statement");
            node.Add(Condition());

            while (Check(Token_Class.AndOp) || Check(Token_Class.OrOp))
            {
                node.Add(Boolean_Operator());
                node.Add(Condition());
            }
            return node;
        }

        /// <summary>Condition -> identifier Condition_Operator Term</summary>
        private Node Condition()
        {
            Node node = new Node("Condition");
            node.Add(Match(Token_Class.Identifier));
            node.Add(Condition_Operator());
            node.Add(Term());
            return node;
        }

        /// <summary>Condition_Operator -> &lt; | &gt; | = | &lt;&gt;</summary>
        private Node Condition_Operator()
        {
            if (Check(Token_Class.LessThanOp)) return Match(Token_Class.LessThanOp);
            if (Check(Token_Class.GreaterThanOp)) return Match(Token_Class.GreaterThanOp);
            if (Check(Token_Class.EqualOp)) return Match(Token_Class.EqualOp);
            if (Check(Token_Class.NotEqualOp)) return Match(Token_Class.NotEqualOp);

            SyntaxError("expected a condition operator ( < , > , = , <> ) but found \"" +
                        CurrentLexeme() + "\"");
            return null;
        }

        /// <summary>Boolean_Operator -> &amp;&amp; | ||</summary>
        private Node Boolean_Operator()
        {
            if (Check(Token_Class.AndOp)) return Match(Token_Class.AndOp);
            return Match(Token_Class.OrOp);
        }

        // ==================================================================
        //  4. Expressions
        // ==================================================================

        /// <summary>Expression -> string_literal | Equation</summary>
        private Node Expression()
        {
            Node node = new Node("Expression");

            if (Check(Token_Class.StringLiteral))
            {
                node.Add(Match(Token_Class.StringLiteral));
                return node;
            }

            node.Add(Equation());
            return node;
        }

        /// <summary>
        /// Equation -> Mul_Expression Add_Tail
        /// Add_Tail -> Add_Operator Mul_Expression Add_Tail | epsilon
        /// </summary>
        private Node Equation()
        {
            Node node = new Node("Equation");
            node.Add(Mul_Expression());

            while (Check(Token_Class.PlusOp) || Check(Token_Class.MinusOp))
            {
                node.Add(Add_Operator());
                node.Add(Mul_Expression());
            }
            return node;
        }

        /// <summary>
        /// Mul_Expression -> Term Mul_Tail
        /// Mul_Tail       -> Mul_Operator Term Mul_Tail | epsilon
        /// </summary>
        private Node Mul_Expression()
        {
            Node node = new Node("Mul_Expression");
            node.Add(Term());

            while (Check(Token_Class.MultiplyOp) || Check(Token_Class.DivideOp))
            {
                node.Add(Mul_Operator());
                node.Add(Term());
            }
            return node;
        }

        /// <summary>
        /// Term      -> number | ( Equation ) | identifier Term_Tail
        /// Term_Tail -> ( Argument_List_Opt ) | epsilon
        /// </summary>
        private Node Term()
        {
            if (Check(Token_Class.Number))
            {
                Node number = new Node("Term");
                number.Add(Match(Token_Class.Number));
                return number;
            }

            if (Check(Token_Class.LParanthesis))
            {
                Node bracketed = new Node("Term");
                bracketed.Add(Match(Token_Class.LParanthesis));
                bracketed.Add(Equation());
                bracketed.Add(Match(Token_Class.RParanthesis));
                return bracketed;
            }

            if (Check(Token_Class.Identifier))
            {
                // Term_Tail: "(" predicts a function call, anything else is epsilon
                if (CheckAhead(1, Token_Class.LParanthesis))
                {
                    return Function_Call();
                }

                Node variable = new Node("Term");
                variable.Add(Match(Token_Class.Identifier));
                return variable;
            }

            SyntaxError("expected a number, an identifier, a function call or \"(\" but found \"" +
                        CurrentLexeme() + "\"");
            return null;
        }

        /// <summary>Function_Call -> identifier ( Argument_List_Opt )</summary>
        private Node Function_Call()
        {
            Node node = new Node("Function_Call");
            node.Add(Match(Token_Class.Identifier));
            node.Add(Match(Token_Class.LParanthesis));
            node.Add(Argument_List_Opt());
            node.Add(Match(Token_Class.RParanthesis));
            return node;
        }

        /// <summary>
        /// Argument_List_Opt -> Argument_List | epsilon
        /// Argument_List     -> Expression More_Arguments
        /// More_Arguments    -> , Expression More_Arguments | epsilon
        /// </summary>
        private Node Argument_List_Opt()
        {
            if (!IsExpressionStart())
            {
                return null;                     // epsilon
            }

            Node node = new Node("Argument_List");
            node.Add(Expression());

            while (Check(Token_Class.Comma))
            {
                node.Add(Match(Token_Class.Comma));
                node.Add(Expression());
            }
            return node;
        }

        /// <summary>Datatype -> int | float | string</summary>
        private Node Datatype()
        {
            if (Check(Token_Class.Int)) return Match(Token_Class.Int);
            if (Check(Token_Class.Float)) return Match(Token_Class.Float);
            if (Check(Token_Class.String)) return Match(Token_Class.String);

            SyntaxError("expected a datatype ( int , float , string ) but found \"" +
                        CurrentLexeme() + "\"");
            return null;
        }

        /// <summary>Add_Operator -> + | -</summary>
        private Node Add_Operator()
        {
            if (Check(Token_Class.PlusOp)) return Match(Token_Class.PlusOp);
            return Match(Token_Class.MinusOp);
        }

        /// <summary>Mul_Operator -> * | /</summary>
        private Node Mul_Operator()
        {
            if (Check(Token_Class.MultiplyOp)) return Match(Token_Class.MultiplyOp);
            return Match(Token_Class.DivideOp);
        }

        // ==================================================================
        //  5. Matching, look-ahead and error handling
        // ==================================================================

        /// <summary>
        /// Consumes the current token if it is the expected one. On a mismatch
        /// the error is reported but the token is NOT consumed, so that a single
        /// missing symbol (a forgotten ";" for example) does not swallow the
        /// statement that follows it.
        /// </summary>
        public Node Match(Token_Class expectedToken)
        {
            if (InputPointer < TokenStream.Count &&
                TokenStream[InputPointer].token_type == expectedToken)
            {
                Node matched = new Node(TokenStream[InputPointer].lex);
                InputPointer++;
                return matched;
            }

            SyntaxError("expected \"" + Scanner.TokenText(expectedToken) +
                        "\" but found \"" + CurrentLexeme() + "\"");
            return null;
        }

        private bool Check(Token_Class expectedToken)
        {
            return InputPointer < TokenStream.Count &&
                   TokenStream[InputPointer].token_type == expectedToken;
        }

        private bool CheckAhead(int offset, Token_Class expectedToken)
        {
            int index = InputPointer + offset;
            return index < TokenStream.Count &&
                   TokenStream[index].token_type == expectedToken;
        }

        private bool CurrentIsDatatype()
        {
            return Check(Token_Class.Int) || Check(Token_Class.Float) || Check(Token_Class.String);
        }

        /// <summary>FIRST(Statement)</summary>
        private bool IsStatementStart()
        {
            return CurrentIsDatatype()
                || Check(Token_Class.Identifier)
                || Check(Token_Class.Read)
                || Check(Token_Class.Write)
                || Check(Token_Class.If)
                || Check(Token_Class.Repeat);
        }

        /// <summary>FIRST(Expression)</summary>
        private bool IsExpressionStart()
        {
            return Check(Token_Class.Number)
                || Check(Token_Class.Identifier)
                || Check(Token_Class.StringLiteral)
                || Check(Token_Class.LParanthesis);
        }

        /// <summary>
        /// Panic-mode recovery: skips tokens until something that can start a new
        /// statement, or a token that closes the construct being parsed, so that
        /// one bad statement produces one error instead of a cascade.
        /// </summary>
        private void SkipToStatementBoundary()
        {
            while (InputPointer < TokenStream.Count
                   && !IsStatementStart()
                   && !Check(Token_Class.RCurlyBracket)
                   && !Check(Token_Class.End)
                   && !Check(Token_Class.Until)
                   && !Check(Token_Class.Else)
                   && !Check(Token_Class.ElseIf)
                   && !Check(Token_Class.Return))
            {
                InputPointer++;
            }
        }

        private string CurrentLexeme()
        {
            return InputPointer < TokenStream.Count ? TokenStream[InputPointer].lex : "end of file";
        }

        private void SyntaxError(string message)
        {
            ErrorCount++;

            if (InputPointer < TokenStream.Count)
            {
                Errors.AddSyntaxError(TokenStream[InputPointer].line_number, message);
            }
            else
            {
                Errors.AddSyntaxErrorAtEnd(message);
            }
        }

        // ==================================================================
        //  6. Displaying the parse tree
        // ==================================================================
        public static TreeNode PrintParseTree(Node root)
        {
            TreeNode tree = new TreeNode("Parse Tree");
            TreeNode treeRoot = PrintTree(root);

            if (treeRoot != null)
            {
                tree.Nodes.Add(treeRoot);
            }
            return tree;
        }

        private static TreeNode PrintTree(Node root)
        {
            if (root == null || root.Name == null)
            {
                return null;
            }

            TreeNode tree = new TreeNode(root.Name);

            foreach (Node child in root.Children)
            {
                TreeNode childNode = PrintTree(child);
                if (childNode != null)
                {
                    tree.Nodes.Add(childNode);
                }
            }
            return tree;
        }
    }
}
