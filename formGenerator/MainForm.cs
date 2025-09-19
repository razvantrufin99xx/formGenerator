/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/20/2025
 * Time: 2:03 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace formGenerator
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		public List<TextBox>tbl = new List<TextBox>();
		public List<TextBox>txlbl = new List<TextBox>();
		public List<TextBox>txlen = new List<TextBox>();
		public List<TextBox>txdt = new List<TextBox>();
		
		public void addX(ref List<TextBox> TL, int x)
		{
			int c = TL.Count;
			TL.Add(new TextBox());
			TL[c].Left = x;
			TL[c].Top = 100 + c*25 ;
			TL[c].Width = 100;
			TL[c].Height = 25;
			this.Controls.Add(TL[c]);
		}
		public void addLn()
		{
			addX(ref tbl, 100);
			addX(ref txlbl, 200);
			addX(ref txlen, 300);
			addX(ref txdt, 400);
		}
		public void addLnOld()
		{
			int c = tbl.Count;
			tbl.Add(new TextBox());
			tbl[c].Left = 100;
			tbl[c].Top = 100 + c*25 ;
			tbl[c].Width = 100;
			tbl[c].Height = 25;
			this.Controls.Add(tbl[c]);
			
			int cl = txlbl.Count;
			txlbl.Add(new TextBox());
			txlbl[cl].Left = 200 ;
			txlbl[cl].Top = 100 + cl*25 ;
			txlbl[cl].Width = 100;
			txlbl[cl].Height = 25;
			this.Controls.Add(txlbl[cl]);
			
			int cll = txlen.Count;
			txlen.Add(new TextBox());
			txlen[cll].Left = 300 ;
			txlen[cll].Top = 100 + cll*25 ;
			txlen[cll].Width = 100;
			txlen[cll].Height = 25;
			this.Controls.Add(txlen[cll]);
			
			int cldt = txdt.Count;
			txdt.Add(new TextBox());
			txdt[cldt].Left = 400 ;
			txdt[cldt].Top = 100 + cldt*25 ;
			txdt[cldt].Width = 100;
			txdt[cldt].Height = 25;
			this.Controls.Add(txdt[cldt]);
		}
		void Button1Click(object sender, EventArgs e)
		{
			
			addLn();
			
		}
		void Button2Click(object sender, EventArgs e)
		{
			for(int i = 0 ; i < tbl.Count ; i++)
			{
				textBox1.Text += "\r\n";
				textBox1.Text += tbl[i].Text + ",";
				textBox1.Text += txlbl[i].Text + ",";
				textBox1.Text += txlen[i].Text + ",";
				textBox1.Text += txdt[i].Text + ";";
			}
		}
		
	}
}
