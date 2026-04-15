using System.Runtime.InteropServices;

namespace Cybersecurite
{
	public class ProfilSecurite
	{
		public int Id { get; set; }
		public int NiveauAcces { get; set; }
		public bool MfaActive { get; set; }
		public bool CompteVerrouille { get; set; }
		public DateTime DateVerrouillage { get; set; }
		public DateTime DerniereConnexion { get; set; }
		public int NbTentativesEchouees { get; set; }


		public ProfilSecurite(int id, int niveauAcces, bool mfaActive) { Id = id; NiveauAcces = niveauAcces; MfaActive = mfaActive; CompteVerrouille = false; DateVerrouillage = DateTime.MinValue; DerniereConnexion = DateTime.Now; NbTentativesEchouees = 0; }




		public override string ToString() { return $"[ProfilSecurite] Id={Id}, Niveau={NiveauAcces}, MFA={MfaActive}, Verrouillé={CompteVerrouille}"; }

		List<ProfilSecurite> listeProfils;
        public Form1() { InitializeComponent(); listeProfils = new List<ProfilSecurite>(); }

        ProfilSecurite profil = new ProfilSecurite(int.Parse(txtIdProfil.Text), int.Parse(txtNiveau.Text), chkMFA.Checked); listeProfils.Add(profil);

        cboIDprofil.Items.Clear();

        foreach (ProfilSecurite p in listeProfils) { cboIDprofil.Items.Add(p.Id); }


	}
}
