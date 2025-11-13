namespace Tarea_Niveles_aislamiento
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Btn_ad = new System.Windows.Forms.Button();
            this.Cobox_nivel = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Btn_Read = new System.Windows.Forms.Button();
            this.Btn_update = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.Text_Name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Text_Sueldo = new System.Windows.Forms.TextBox();
            this.Text_Id = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.List_1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BTNMostar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Btn_ad
            // 
            this.Btn_ad.Location = new System.Drawing.Point(73, 199);
            this.Btn_ad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_ad.Name = "Btn_ad";
            this.Btn_ad.Size = new System.Drawing.Size(182, 35);
            this.Btn_ad.TabIndex = 1;
            this.Btn_ad.Text = "Agregar Dato";
            this.Btn_ad.UseVisualStyleBackColor = true;
            this.Btn_ad.Click += new System.EventHandler(this.Btn_ad_Click);
            // 
            // Cobox_nivel
            // 
            this.Cobox_nivel.FormattingEnabled = true;
            this.Cobox_nivel.Location = new System.Drawing.Point(70, 96);
            this.Cobox_nivel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Cobox_nivel.Name = "Cobox_nivel";
            this.Cobox_nivel.Size = new System.Drawing.Size(283, 28);
            this.Cobox_nivel.TabIndex = 2;
            this.Cobox_nivel.SelectedIndexChanged += new System.EventHandler(this.Cobox_nivel_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(66, 48);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nivel de Transaccion";
            // 
            // Btn_Read
            // 
            this.Btn_Read.Location = new System.Drawing.Point(73, 274);
            this.Btn_Read.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_Read.Name = "Btn_Read";
            this.Btn_Read.Size = new System.Drawing.Size(182, 35);
            this.Btn_Read.TabIndex = 1;
            this.Btn_Read.Text = "Leer Dato";
            this.Btn_Read.UseVisualStyleBackColor = true;
            this.Btn_Read.Click += new System.EventHandler(this.Btn_Read_Click);
            // 
            // Btn_update
            // 
            this.Btn_update.Location = new System.Drawing.Point(70, 361);
            this.Btn_update.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Btn_update.Name = "Btn_update";
            this.Btn_update.Size = new System.Drawing.Size(182, 35);
            this.Btn_update.TabIndex = 1;
            this.Btn_update.Text = "Modificar Dato";
            this.Btn_update.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(706, 48);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nombre";
            // 
            // Text_Name
            // 
            this.Text_Name.Location = new System.Drawing.Point(668, 98);
            this.Text_Name.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_Name.Name = "Text_Name";
            this.Text_Name.Size = new System.Drawing.Size(180, 26);
            this.Text_Name.TabIndex = 5;
            this.Text_Name.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(993, 58);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Sueldo";
            // 
            // Text_Sueldo
            // 
            this.Text_Sueldo.Location = new System.Drawing.Point(912, 98);
            this.Text_Sueldo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_Sueldo.Name = "Text_Sueldo";
            this.Text_Sueldo.Size = new System.Drawing.Size(180, 26);
            this.Text_Sueldo.TabIndex = 5;
            this.Text_Sueldo.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Text_Id
            // 
            this.Text_Id.Location = new System.Drawing.Point(420, 98);
            this.Text_Id.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Text_Id.Name = "Text_Id";
            this.Text_Id.Size = new System.Drawing.Size(180, 26);
            this.Text_Id.TabIndex = 5;
            this.Text_Id.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(491, 48);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Id";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // List_1
            // 
            this.List_1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.List_1.HideSelection = false;
            this.List_1.Location = new System.Drawing.Point(329, 208);
            this.List_1.Name = "List_1";
            this.List_1.Size = new System.Drawing.Size(297, 197);
            this.List_1.TabIndex = 7;
            this.List_1.UseCompatibleStateImageBehavior = false;
            this.List_1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Id";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Nombre";
            this.columnHeader2.Width = 91;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Sueldo";
            this.columnHeader3.Width = 96;
            // 
            // BTNMostar
            // 
            this.BTNMostar.Location = new System.Drawing.Point(773, 237);
            this.BTNMostar.Name = "BTNMostar";
            this.BTNMostar.Size = new System.Drawing.Size(96, 36);
            this.BTNMostar.TabIndex = 8;
            this.BTNMostar.Text = "Consultar";
            this.BTNMostar.UseVisualStyleBackColor = true;
            this.BTNMostar.Click += new System.EventHandler(this.BTNMostar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1200, 477);
            this.Controls.Add(this.BTNMostar);
            this.Controls.Add(this.List_1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Text_Id);
            this.Controls.Add(this.Text_Sueldo);
            this.Controls.Add(this.Text_Name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Cobox_nivel);
            this.Controls.Add(this.Btn_update);
            this.Controls.Add(this.Btn_Read);
            this.Controls.Add(this.Btn_ad);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Transacciones";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Btn_ad;
        private System.Windows.Forms.ComboBox Cobox_nivel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Btn_Read;
        private System.Windows.Forms.Button Btn_update;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Text_Name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Text_Sueldo;
        private System.Windows.Forms.TextBox Text_Id;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListView List_1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Button BTNMostar;
    }
}

