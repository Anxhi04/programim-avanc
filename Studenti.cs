using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    internal class Studenti
    {
        public string Emri { get; set; } = "";
        public string Mbiemri { get; set; } = "";
        public string Email { get; set; } = "";
        public int Mosha { get; set; }
        public string NiveliStudimeve { get; set; } = "";
        public List<string> Interesat { get; set; } = new List<string>();

    }
}
