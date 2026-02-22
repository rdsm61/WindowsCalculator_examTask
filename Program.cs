using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SimpleCalculator
{
    class Program
    {
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			//Application.EnableVisualStyles();
			Application.Run(CalcForms.calcSimple);
		}

	}
	public static class CalcForms
	{
		public static CalcUI calcSimple = new CalcUI();
		public static CalcEngineer calcAdvanced = new CalcEngineer();
	}
}
