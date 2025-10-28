namespace WinFormsApp4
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtcedula = new TextBox();
            txtnombres = new TextBox();
            txtdireccion = new TextBox();
            txttelefono = new TextBox();
            txtmail = new TextBox();
            btngrabarcliente = new Button();
            errorProvider1 = new ErrorProvider(components);
            label6 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 50);
            label1.Name = "label1";
            label1.Size = new Size(56, 23);
            label1.TabIndex = 0;
            label1.Text = "Cedula:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(3, 90);
            label2.Name = "label2";
            label2.Size = new Size(65, 23);
            label2.TabIndex = 1;
            label2.Text = "Nombres:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(3, 122);
            label3.Name = "label3";
            label3.Size = new Size(65, 23);
            label3.TabIndex = 2;
            label3.Text = "Direccion:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(3, 158);
            label4.Name = "label4";
            label4.Size = new Size(65, 23);
            label4.TabIndex = 3;
            label4.Text = "Telefono:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(3, 191);
            label5.Name = "label5";
            label5.Size = new Size(65, 23);
            label5.TabIndex = 4;
            label5.Text = "Mail:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtcedula
            // 
            txtcedula.Location = new Point(74, 51);
            txtcedula.MaxLength = 10;
            txtcedula.Name = "txtcedula";
            txtcedula.Size = new Size(100, 23);
            txtcedula.TabIndex = 0;
            txtcedula.Validating += txtCedula_Validating;
            // 
            // txtnombres
            // 
            txtnombres.Location = new Point(74, 90);
            txtnombres.Name = "txtnombres";
            txtnombres.Size = new Size(169, 23);
            txtnombres.TabIndex = 1;
            txtnombres.Validating += txtnombres_Validating;
            // 
            // txtdireccion
            // 
            txtdireccion.Location = new Point(74, 122);
            txtdireccion.Name = "txtdireccion";
            txtdireccion.Size = new Size(169, 23);
            txtdireccion.TabIndex = 2;
            txtdireccion.Validating += txtdireccion_Validating;
            // 
            // txttelefono
            // 
            txttelefono.Location = new Point(74, 158);
            txttelefono.MaxLength = 10;
            txttelefono.Name = "txttelefono";
            txttelefono.Size = new Size(100, 23);
            txttelefono.TabIndex = 3;
            txttelefono.Validating += txttelefono_Validating;
            // 
            // txtmail
            // 
            txtmail.Location = new Point(74, 187);
            txtmail.Name = "txtmail";
            txtmail.Size = new Size(169, 23);
            txtmail.TabIndex = 4;
            txtmail.Validating += txtmail_Validating;
            // 
            // btngrabarcliente
            // 
            btngrabarcliente.BackColor = Color.Olive;
            btngrabarcliente.FlatAppearance.BorderSize = 0;
            btngrabarcliente.FlatStyle = FlatStyle.Flat;
            btngrabarcliente.Font = new Font("SimSun", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            btngrabarcliente.ForeColor = Color.Black;
            btngrabarcliente.Location = new Point(74, 228);
            btngrabarcliente.Name = "btngrabarcliente";
            btngrabarcliente.Size = new Size(169, 23);
            btngrabarcliente.TabIndex = 5;
            btngrabarcliente.Text = "Grabar Vendedor";
            btngrabarcliente.UseVisualStyleBackColor = false;
            btngrabarcliente.Click += btngrabarcliente_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("SimSun", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label6.Location = new Point(12, 9);
            label6.Name = "label6";
            label6.Size = new Size(274, 21);
            label6.TabIndex = 6;
            label6.Text = "Registro de Vendedores";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(313, 312);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 312);
            Controls.Add(label6);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtnombres);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(txttelefono);
            Controls.Add(txtdireccion);
            Controls.Add(txtmail);
            Controls.Add(btngrabarcliente);
            Controls.Add(txtcedula);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Facturador ISTLC";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtcedula;
        private TextBox txtnombres;
        private TextBox txtdireccion;
        private TextBox txttelefono;
        private TextBox txtmail;
        private Button btngrabarcliente;
        private ErrorProvider errorProvider1;
        private Label label6;
        private PictureBox pictureBox1;
    }
}