using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	enum Szerepkor
	{
		Kertesz,
		Technikus,
		Admin
	}
	internal class Kezelo
	{
		private string nev;
		private string azonosito;
		private Szerepkor szerep;

		public Kezelo(string nev, string azonosito, Szerepkor szerep)
		{
			this.nev = nev;
			this.azonosito = azonosito;
			this.szerep = szerep;
		}

		public string Nev { get => nev; set => nev = value; }
		public string Azonosito { get => azonosito; set => azonosito = value; }
		internal Szerepkor Szerep{ get => szerep; set => szerep = value; }

	}
}
