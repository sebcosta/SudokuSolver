using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SudokuSolver
{
    public partial class Form1 : Form
    {
        //-------------------------------------------------------
        TextBox[,] tb;
        int[,] starting_table;
        int[,] solution;
        bool solved;

        //-------------------------------------------------------
        public Form1()
        {
            int i, j;

            InitializeComponent();

            lblVersion.Text = "Sudoku solver 1.00";
            lblLink.Text = "http://sebcosta.altervista.org";

            tb = new TextBox[9, 9];

            for ( i=0; i<9; i++ )
            {
                for( j=0; j<9; j++ )
                {
                    tb[i, j] = new TextBox();
                    pnlMain.Controls.Add(tb[i, j], j, i);
                    tb[i, j].Visible = true;
                }
            }

            starting_table = new int[9,9];
            solution = new int[9, 9];

            solved = false;
        }

        //-------------------------------------------------------
        private void UpdateTable(int [,]ar)
        {
            int i, j;

            for (i = 0; i < 9; i++)
            {
                for (j = 0; j < 9; j++)
                {
                    if( ( ar[i,j] < 1) || ( ar[i,j] > 9) )
                        tb[i, j].Text = "";
                    else
                        tb[i, j].Text = ar[i, j].ToString();
                }
            }
        }

        //-------------------------------------------------------
        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (solved)
                return;

            int i, j;

            for( i=0; i<9; i++ )
            {
                for (j = 0; j < 9; j++)
                {
                    starting_table[i, j] = 0;
                    try
                    {
                        starting_table[i, j] = Convert.ToUInt16(tb[i, j].Text);
                    }
                    catch { }
                    if ((starting_table[i, j] < 0) || (starting_table[i, j] > 9))
                        starting_table[i, j] = 0;
                }
            }

            Solver slv = new Solver(starting_table);

            if ( slv.Solve(solution) )
            {
                solved = true;
                UpdateTable(solution);
            }
        }

        //-------------------------------------------------------
        private void btnReset_Click(object sender, EventArgs e)
        {
            if (solved)
            {
                UpdateTable(starting_table);
                solved = false;
            }
        }

        //-------------------------------------------------------
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        //-------------------------------------------------------
        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://sebcosta.altervista.org");
            }
            catch { }
        }
    }
}
