namespace ListaTarefas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            listbox1 = new ListBox();
            bntAdicionartarefa = new Button();
            bnt2 = new Button();
            bntMarcar = new Button();
            txtTarefa = new TextBox();
            lblTarefa = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // listbox1
            // 
            listbox1.BackColor = SystemColors.Info;
            listbox1.FormattingEnabled = true;
            listbox1.Location = new Point(411, 12);
            listbox1.Name = "listbox1";
            listbox1.Size = new Size(180, 329);
            listbox1.TabIndex = 0;
            // 
            // bntAdicionartarefa
            // 
            bntAdicionartarefa.BackColor = SystemColors.Info;
            bntAdicionartarefa.Location = new Point(12, 339);
            bntAdicionartarefa.Name = "bntAdicionartarefa";
            bntAdicionartarefa.Size = new Size(160, 52);
            bntAdicionartarefa.TabIndex = 1;
            bntAdicionartarefa.Text = "Adicionar Tarefa";
            bntAdicionartarefa.UseVisualStyleBackColor = false;
            bntAdicionartarefa.Click += bntAdicionartarefa_Click;
            // 
            // bnt2
            // 
            bnt2.BackColor = SystemColors.Info;
            bnt2.Location = new Point(12, 267);
            bnt2.Name = "bnt2";
            bnt2.Size = new Size(160, 52);
            bnt2.TabIndex = 2;
            bnt2.Text = "Remover Tarefa";
            bnt2.UseVisualStyleBackColor = false;
            // 
            // bntMarcar
            // 
            bntMarcar.BackColor = SystemColors.Info;
            bntMarcar.Location = new Point(12, 197);
            bntMarcar.Name = "bntMarcar";
            bntMarcar.Size = new Size(160, 52);
            bntMarcar.TabIndex = 3;
            bntMarcar.Text = "Marcar Tarefa";
            bntMarcar.UseVisualStyleBackColor = false;
            // 
            // txtTarefa
            // 
            txtTarefa.Location = new Point(12, 52);
            txtTarefa.Name = "txtTarefa";
            txtTarefa.Size = new Size(374, 31);
            txtTarefa.TabIndex = 4;
            // 
            // lblTarefa
            // 
            lblTarefa.AutoSize = true;
            lblTarefa.BackColor = Color.Transparent;
            lblTarefa.ForeColor = SystemColors.ButtonHighlight;
            lblTarefa.Location = new Point(12, 12);
            lblTarefa.Name = "lblTarefa";
            lblTarefa.Size = new Size(179, 25);
            lblTarefa.TabIndex = 5;
            lblTarefa.Text = "Tarefa para adicionar:";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(217, 267);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 148);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackgroundImage = Properties.Resources._4fd0548bf81d7a518659ebcaf79537bc;
            ClientSize = new Size(603, 450);
            Controls.Add(pictureBox1);
            Controls.Add(lblTarefa);
            Controls.Add(txtTarefa);
            Controls.Add(bntMarcar);
            Controls.Add(bnt2);
            Controls.Add(bntAdicionartarefa);
            Controls.Add(listbox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "Lista de Tarefas";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listbox1;
        private Button bntAdicionartarefa;
        private Button bnt2;
        private Button bntMarcar;
        private TextBox txtTarefa;
        private Label lblTarefa;
        private PictureBox pictureBox1;
    }
}
