using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    public partial class Form1 : Form
    {
        Figura[] figuras;

        public Form1()
        {
            InitializeComponent();
            figuras = new Figura[3] 
            {
                new Circulo(30),
                new Rectangulo(55,70),
                new Cuadrado(90),
            };

        }

        private Random random = new Random();

        private Color GenerarColorConContraste()
        {
            Color color;

            do
            {
                color = Color.FromArgb(
                    random.Next(256),
                    random.Next(256),
                    random.Next(256)
                );
            }
            while(EsColorMuyClaro(color));
        
            return color;
        }

        private bool EsColorMuyClaro(Color color)
        {
            double brillo = color.R * 0.299 + color.G * 0.587 + color.B * 0.114;
            return brillo > 200;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics gr = pictureBox1.CreateGraphics();

            for (int i = 0; i < figuras.Length; i++)
            {
                Color color = GenerarColorConContraste();

                Pen pen = new Pen(color);

                figuras[i].Dibujar(pen, gr, 30 + i * 130, 50);
            }
        }
    }
}
