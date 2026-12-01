using ProjetoVenda.controle;
using ProjetoVenda.modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoVenda.formularios
{
    public partial class frmGeraRelatorio : Form
    {
        public frmGeraRelatorio()
        {
            InitializeComponent();
        }

        private void frmGeraRelatorio_Load(object sender, EventArgs e)
        {
            int mes = DateTime.Now.Month;
            int ano = DateTime.Now.Year;

            numMes.Value = mes;
            numAno.Value = ano;

        }

        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            int mes = (int)this.numMes.Value;
            int ano = (int)this.numAno.Value;

            Relatorio relatorio = new Relatorio();
            VendaControle vendaControle = new VendaControle();
            List<Venda> lista = vendaControle.listarVendaMes(mes, ano);
            var documento = relatorio.gerarRelatorioMensal(lista);
            relatorio.salvarPdf(documento);
        }

        private void btnGerarRelatorio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                this.btnGerarRelatorio_Click(this, EventArgs.Empty);
            }
        }
    }
}
