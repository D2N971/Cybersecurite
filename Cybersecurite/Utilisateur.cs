using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using static Cybersecurite.Utilisateur;

namespace Cybersecurite
{
	public class Utilisateur
	{
	    public int Id { get; set; }
		public string Nom { get; set; }
		public string Email { get; set; }
		public string MotDePasseHash { get; set; }
		public DateTime DateCreation { get; set; }
        public int ProfilSecuriteId { get; set; }
		public ProfilSecurite ProfilSecurite { get; set; }
        public Utilisateur(int id, string nom, string email, string motDePasseHash,ProfilSecurite p) { Id = id; Nom = nom; Email = email; MotDePasseHash = motDePasseHash; DateCreation = DateTime.Now; p = ProfilSecurite; }
        public override string ToString() { return $"[Utilisateur] Id={Id}, Nom={Nom}, Email={Email}, mdp={MotDePasseHash},profil={ProfilSecuriteId}, Date de creation={DateCreation}"; }

		
	}
}
