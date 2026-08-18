using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Tiny_Compiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompile_Click(object sender, EventArgs e)
        {
            ClearOutput();

            string sourceCode = txtSource.Text;
            if (sourceCode.Trim().Length == 0)
            {
                lblStatus.ForeColor = Color.DimGray;
                lblStatus.Text = "Nothing to compile.";
                return;
            }

            TinyCompiler.Start_Compiling(sourceCode);

            PrintTokens();
            PrintParseTree();
            PrintErrors();
            PrintStatus();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Tiny source files (*.tiny;*.txt)|*.tiny;*.txt|All files (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtSource.Text = File.ReadAllText(dialog.FileName);
                    ClearOutput();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSource.Clear();
            ClearOutput();
        }

        // ------------------------------------------------------------------
        //  Output panes
        // ------------------------------------------------------------------
        private void PrintTokens()
        {
            foreach (Token token in TinyCompiler.TinyScanner.Tokens)
            {
                dgvTokens.Rows.Add(token.lex, token.token_type.ToString(), token.line_number);
            }
        }

        private void PrintParseTree()
        {
            treeParse.Nodes.Add(Parser.PrintParseTree(TinyCompiler.treeroot));
            treeParse.ExpandAll();

            if (treeParse.Nodes.Count > 0)
            {
                treeParse.Nodes[0].EnsureVisible();
            }
        }

        private void PrintErrors()
        {
            foreach (string error in Errors.Error_List)
            {
                txtErrors.Text += error;
            }
        }

        private void PrintStatus()
        {
            int errorCount = Errors.Error_List.Count;

            if (errorCount == 0)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "Parsing completed successfully - the program follows the Tiny grammar.";
            }
            else
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text = string.Format("Compilation finished with {0} error{1}.",
                                               errorCount, errorCount == 1 ? "" : "s");
            }
        }

        private void ClearOutput()
        {
            dgvTokens.Rows.Clear();
            treeParse.Nodes.Clear();
            txtErrors.Clear();
            lblStatus.Text = "";
            Errors.Clear();
        }
    }
}
