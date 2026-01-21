using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EwidencjaPojazdow 
{
    public partial class btnRaport : Form
    {
      
        List<Pojazd> listaPojazdow = new List<Pojazd>();

        public btnRaport()
        {
            
            InitializeComponent();
            KonfigurujGrid();
        }

        private void KonfigurujGrid()
        {
            dgvPojazdy.DataSource = null;
            dgvPojazdy.DataSource = listaPojazdow;
        }

      
        private void btnDodaj_Click(object sender, EventArgs e)
        {
            try
            {
                Pojazd auto = new Pojazd();
                auto.NrRejestracyjny = txtNrRejestracyjny.Text;
                auto.Marka = txtMarka.Text;
                auto.Model = txtModel.Text;
                auto.Wlasciciel = txtWlasciciel.Text;
                auto.DataPrzegladu = dtpDataPrzegladu.Value;

                if (int.TryParse(txtRok.Text, out int rok))
                {
                    auto.RokProdukcji = rok;
                }
                else
                {
                    MessageBox.Show("Rok musi być liczbą!");
                    return;
                }

                listaPojazdow.Add(auto);

                dgvPojazdy.DataSource = null;
                dgvPojazdy.DataSource = listaPojazdow;

                MessageBox.Show("Dodano!");
                WyczyscPola();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd: " + ex.Message);
            }
        }

        private void WyczyscPola()
        {
            txtNrRejestracyjny.Text = "";
            txtMarka.Text = "";
            txtModel.Text = "";
            txtRok.Text = "";
            txtWlasciciel.Text = "";
        }

        private void btnDrukuj_Click(object sender, EventArgs e)
        {
            
            FormRaport oknoRaportu = new FormRaport();

         
            oknoRaportu.ZaladujRaport(listaPojazdow);

         
            oknoRaportu.ShowDialog();
        }

        private void btnDrukuj_Click_1(object sender, EventArgs e)
        {
           
            if (listaPojazdow.Count == 0)
            {
                MessageBox.Show("Najpierw dodaj pojazd do listy!");
                return;
            }

           
            FormRaport okno = new FormRaport();

            
            okno.ZaladujRaport(listaPojazdow);

            okno.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
