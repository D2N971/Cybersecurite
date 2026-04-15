using System.Runtime.InteropServices;
using Cybersecurite;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace form
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{

		}

		public partial class Form1 : Form
		{
			// Déclarations au niveau de la CLASSE (pas dans un bouton)
			List<ProfilSecurite> listeProfils;
			List<Utilisateur> listeUtilisateurs;

			public Form1()
			{
				InitializeComponent();
				listeProfils = new List<ProfilSecurite>();
				listeUtilisateurs = new List<Utilisateur>();
			}

			// Bouton Valider PROFIL
			private void button2_Click(object sender, EventArgs e)
			{
				ProfilSecurite profil = new ProfilSecurite(
					int.Parse(txtIdProfil.Text),
					int.Parse(txtNiveau.Text),
					chkMFA.Checked
				);
				listeProfils.Add(profil);

				// Vider et recharger le combobox
				cboIDprofil.Items.Clear();
				foreach (ProfilSecurite p in listeProfils)
				{
					cboIDprofil.Items.Add(p.Id);
				}
			}

			// Bouton Valider UTILISATEUR
			private void button1_Click(object sender, EventArgs e)
			{
				ProfilSecurite profilSelectionne = null;
				int idSelectionne = (int)cboIDprofil.SelectedItem;

				profilSelectionne = listeProfils.Find(p => p.Id == idSelectionne);

				Utilisateur user = new Utilisateur(
					int.Parse(txtIdUser.Text),
					txtNom.Text,
					txtEmail.Text,
					txtMdp.Text
				);
				user.ProfilSecuriteId = profilSelectionne.Id;
				user.ProfilSecurite = profilSelectionne;

				// Ajouter à la liste et rafraîchir la ListBox
				listeUtilisateurs.Add(user);

				lsbUtilisateur.Items.Clear();
				foreach (Utilisateur u in listeUtilisateurs)
				{
					lsbUtilisateur.Items.Add(u.ToString());
				}
			}
		}