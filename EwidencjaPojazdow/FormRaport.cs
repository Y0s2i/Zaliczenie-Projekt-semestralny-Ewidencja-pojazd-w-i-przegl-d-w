using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EwidencjaPojazdow
{
    public partial class FormRaport : Form
    {
        public FormRaport()
        {
            InitializeComponent();

           
            this.Controls.Add(this.reportViewer1);

            this.reportViewer1.Dock = DockStyle.Fill;

            this.reportViewer1.Visible = true;
            
        }

        public void ZaladujRaport(List<Pojazd> listaPojazdow)
        {
           
            this.reportViewer1.Reset();

            this.reportViewer1.LocalReport.ReportEmbeddedResource = "EwidencjaPojazdow.RaportPojazdow.rdlc";

            this.reportViewer1.LocalReport.DataSources.Clear();

           
            ReportDataSource rds = new ReportDataSource("DataSet1", listaPojazdow);
            this.reportViewer1.LocalReport.DataSources.Add(rds);

           
            this.reportViewer1.RefreshReport();
        }

        private void FormRaport_Load(object sender, EventArgs e)
        {
            
        }
    }
}