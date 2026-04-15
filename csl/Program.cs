using Cybersecurite;
ProfilSecurite profil1 = new ProfilSecurite(1, 5, true);


Console.WriteLine(profil1.ToString());

Utilisateur user1 = new Utilisateur(1, "Alice", "toto@libre.fr", "hash123",profil1);


Console.WriteLine(user1.ToString());

