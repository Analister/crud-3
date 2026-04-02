namespace crud_3
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Incert = new System.Windows.Forms.Button();
            this.PersonalID = new System.Windows.Forms.Label();
            this.Lastname = new System.Windows.Forms.Label();
            this.FirstName = new System.Windows.Forms.Label();
            this.Buscar = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.TxtPërsonal = new System.Windows.Forms.TextBox();
            this.TxtLastName = new System.Windows.Forms.TextBox();
            this.TxtFirstName = new System.Windows.Forms.TextBox();
            this.digPersonaID = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.digPersonaID)).BeginInit();
            this.SuspendLayout();
            // 
            // Incert
            // 
            this.Incert.Location = new System.Drawing.Point(26, 385);
            this.Incert.Name = "Incert";
            this.Incert.Size = new System.Drawing.Size(75, 23);
            this.Incert.TabIndex = 0;
            this.Incert.Text = "Insert";
            this.Incert.UseVisualStyleBackColor = true;
            this.Incert.Click += new System.EventHandler(this.Incert_Click);
            // 
            // PersonalID
            // 
            this.PersonalID.AutoSize = true;
            this.PersonalID.Location = new System.Drawing.Point(295, 39);
            this.PersonalID.Name = "PersonalID";
            this.PersonalID.Size = new System.Drawing.Size(71, 16);
            this.PersonalID.TabIndex = 1;
            this.PersonalID.Text = "PersonaID";
            // 
            // Lastname
            // 
            this.Lastname.AutoSize = true;
            this.Lastname.Location = new System.Drawing.Point(295, 102);
            this.Lastname.Name = "Lastname";
            this.Lastname.Size = new System.Drawing.Size(69, 16);
            this.Lastname.TabIndex = 2;
            this.Lastname.Text = "Lastname ";
            // 
            // FirstName
            // 
            this.FirstName.AutoSize = true;
            this.FirstName.Location = new System.Drawing.Point(295, 162);
            this.FirstName.Name = "FirstName";
            this.FirstName.Size = new System.Drawing.Size(69, 16);
            this.FirstName.TabIndex = 3;
            this.FirstName.Text = "FirstName";
            // 
            // Buscar
            // 
            this.Buscar.Location = new System.Drawing.Point(141, 385);
            this.Buscar.Name = "Buscar";
            this.Buscar.Size = new System.Drawing.Size(75, 23);
            this.Buscar.TabIndex = 4;
            this.Buscar.Text = "Buscar";
            this.Buscar.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(273, 385);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(87, 23);
            this.button3.TabIndex = 5;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(405, 385);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(92, 23);
            this.button4.TabIndex = 6;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(548, 385);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(94, 26);
            this.button5.TabIndex = 7;
            this.button5.Text = "button5";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(694, 388);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 23);
            this.button6.TabIndex = 8;
            this.button6.Text = "button6";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // TxtPërsonal
            // 
            this.TxtPërsonal.Location = new System.Drawing.Point(381, 33);
            this.TxtPërsonal.Name = "TxtPërsonal";
            this.TxtPërsonal.Size = new System.Drawing.Size(116, 22);
            this.TxtPërsonal.TabIndex = 9;
            // 
            // TxtLastName
            // 
            this.TxtLastName.Location = new System.Drawing.Point(381, 96);
            this.TxtLastName.Name = "TxtLastName";
            this.TxtLastName.Size = new System.Drawing.Size(116, 22);
            this.TxtLastName.TabIndex = 10;
            // 
            // TxtFirstName
            // 
            this.TxtFirstName.Location = new System.Drawing.Point(381, 156);
            this.TxtFirstName.Name = "TxtFirstName";
            this.TxtFirstName.Size = new System.Drawing.Size(116, 22);
            this.TxtFirstName.TabIndex = 11;
            // 
            // digPersonaID
            // 
            this.digPersonaID.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.digPersonaID.Location = new System.Drawing.Point(26, 203);
            this.digPersonaID.Name = "digPersonaID";
            this.digPersonaID.RowHeadersWidth = 51;
            this.digPersonaID.RowTemplate.Height = 24;
            this.digPersonaID.Size = new System.Drawing.Size(743, 158);
            this.digPersonaID.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.digPersonaID);
            this.Controls.Add(this.TxtFirstName);
            this.Controls.Add(this.TxtLastName);
            this.Controls.Add(this.TxtPërsonal);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.Buscar);
            this.Controls.Add(this.FirstName);
            this.Controls.Add(this.Lastname);
            this.Controls.Add(this.PersonalID);
            this.Controls.Add(this.Incert);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.digPersonaID)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Incert;
        private System.Windows.Forms.Label PersonalID;
        private System.Windows.Forms.Label Lastname;
        private System.Windows.Forms.Label FirstName;
        private System.Windows.Forms.Button Buscar;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TextBox TxtPërsonal;
        private System.Windows.Forms.TextBox TxtLastName;
        private System.Windows.Forms.TextBox TxtFirstName;
        private System.Windows.Forms.DataGridView digPersonaID;
    }
}

