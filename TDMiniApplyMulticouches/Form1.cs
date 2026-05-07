using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace TDMiniApplyMulticouches
{
    public partial class Form1 : Form
    {
        private PersonneBLL bll = new PersonneBLL();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            string input = txtData.Text.Trim();

           
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show(
                    "Veuillez entrer un ID (entier positif).","Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

            int id;
            if (!int.TryParse(input, out id))
            {
                MessageBox.Show( 
                    "L'ID doit être un entier valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

            if (id <= 0)
            {
                MessageBox.Show(
                    "L'ID doit être un entier strictement positif.","Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

           
            var result = PersonneBLL.RechercherPersonnes(id);

            if (result.Rows.Count == 0)
            {
                MessageBox.Show(
                    $"Aucun enregistrement trouvé avec l'ID {id}.", "Aucun résultat", MessageBoxButtons.OK, MessageBoxIcon.Information
                );

                dataGridView1.DataSource = null;
            }
            else
            {
                dataGridView1.DataSource = result;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = PersonneBLL.ObtenirPersonnes();
        }
    }
}
