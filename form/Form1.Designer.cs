namespace form
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			txtIdProfil = new TextBox();
			txtNiveau = new TextBox();
			chkMFA = new CheckBox();
			button1 = new Button();
			txtIdUser = new TextBox();
			txtNom = new TextBox();
			txtEmail = new TextBox();
			txtMdp = new TextBox();
			button2 = new Button();
			groupBox1 = new GroupBox();
			label2 = new Label();
			label1 = new Label();
			groupBox2 = new GroupBox();
			label7 = new Label();
			comboBox1 = new ComboBox();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// txtIdProfil
			// 
			txtIdProfil.Location = new Point(79, 44);
			txtIdProfil.Name = "txtIdProfil";
			txtIdProfil.Size = new Size(125, 27);
			txtIdProfil.TabIndex = 0;
			// 
			// txtNiveau
			// 
			txtNiveau.Location = new Point(79, 114);
			txtNiveau.Name = "txtNiveau";
			txtNiveau.Size = new Size(125, 27);
			txtNiveau.TabIndex = 1;
			// 
			// chkMFA
			// 
			chkMFA.AutoSize = true;
			chkMFA.Location = new Point(91, 185);
			chkMFA.Name = "chkMFA";
			chkMFA.Size = new Size(60, 24);
			chkMFA.TabIndex = 2;
			chkMFA.Text = "MFA";
			chkMFA.UseVisualStyleBackColor = true;
			chkMFA.CheckedChanged += checkBox1_CheckedChanged;
			// 
			// button1
			// 
			button1.Location = new Point(82, 285);
			button1.Name = "button1";
			button1.Size = new Size(94, 29);
			button1.TabIndex = 3;
			button1.Text = "Valider";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// txtIdUser
			// 
			txtIdUser.Location = new Point(100, 44);
			txtIdUser.Name = "txtIdUser";
			txtIdUser.Size = new Size(125, 27);
			txtIdUser.TabIndex = 4;
			// 
			// txtNom
			// 
			txtNom.Location = new Point(100, 96);
			txtNom.Name = "txtNom";
			txtNom.Size = new Size(125, 27);
			txtNom.TabIndex = 5;
			// 
			// txtEmail
			// 
			txtEmail.Location = new Point(100, 144);
			txtEmail.Name = "txtEmail";
			txtEmail.Size = new Size(125, 27);
			txtEmail.TabIndex = 6;
			// 
			// txtMdp
			// 
			txtMdp.Location = new Point(100, 185);
			txtMdp.Name = "txtMdp";
			txtMdp.Size = new Size(125, 27);
			txtMdp.TabIndex = 7;
			// 
			// button2
			// 
			button2.Location = new Point(57, 273);
			button2.Name = "button2";
			button2.Size = new Size(94, 29);
			button2.TabIndex = 8;
			button2.Text = "Valider";
			button2.UseVisualStyleBackColor = true;
			button2.Click += button2_Click;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(txtIdProfil);
			groupBox1.Controls.Add(txtNiveau);
			groupBox1.Controls.Add(chkMFA);
			groupBox1.Controls.Add(button2);
			groupBox1.Location = new Point(195, 74);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(309, 356);
			groupBox1.TabIndex = 9;
			groupBox1.TabStop = false;
			groupBox1.Text = "Profil";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(24, 121);
			label2.Name = "label2";
			label2.Size = new Size(55, 20);
			label2.TabIndex = 5;
			label2.Text = "Niveau";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(24, 47);
			label1.Name = "label1";
			label1.Size = new Size(24, 20);
			label1.TabIndex = 4;
			label1.Text = "ID";
			label1.Click += label1_Click;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(label7);
			groupBox2.Controls.Add(comboBox1);
			groupBox2.Controls.Add(button1);
			groupBox2.Controls.Add(label6);
			groupBox2.Controls.Add(label5);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(label3);
			groupBox2.Controls.Add(txtMdp);
			groupBox2.Controls.Add(txtIdUser);
			groupBox2.Controls.Add(txtNom);
			groupBox2.Controls.Add(txtEmail);
			groupBox2.Location = new Point(852, 74);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(329, 356);
			groupBox2.TabIndex = 10;
			groupBox2.TabStop = false;
			groupBox2.Text = "Utilisateur";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(25, 235);
			label7.Name = "label7";
			label7.Size = new Size(60, 20);
			label7.TabIndex = 13;
			label7.Text = "IDprofil";
			// 
			// comboBox1
			// 
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new Point(93, 232);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(151, 28);
			comboBox1.TabIndex = 12;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(45, 189);
			label6.Name = "label6";
			label6.Size = new Size(40, 20);
			label6.TabIndex = 11;
			label6.Text = "Mdp";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(45, 147);
			label5.Name = "label5";
			label5.Size = new Size(46, 20);
			label5.TabIndex = 10;
			label5.Text = "email";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(45, 103);
			label4.Name = "label4";
			label4.Size = new Size(42, 20);
			label4.TabIndex = 9;
			label4.Text = "Nom";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(45, 47);
			label3.Name = "label3";
			label3.Size = new Size(24, 20);
			label3.TabIndex = 6;
			label3.Text = "ID";
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1415, 531);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "Form1";
			Text = "Form1";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private TextBox txtIdProfil;
		private TextBox txtNiveau;
		private CheckBox chkMFA;
		private Button button1;
		private TextBox txtIdUser;
		private TextBox txtNom;
		private TextBox txtEmail;
		private TextBox txtMdp;
		private Button button2;
		private GroupBox groupBox1;
		private Label label2;
		private Label label1;
		private GroupBox groupBox2;
		private Label label6;
		private Label label5;
		private Label label4;
		private Label label3;
		private Label label7;
		private ComboBox comboBox1;
	}
}
