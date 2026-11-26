namespace Gerenciador_Veiculos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtModelo = new TextBox();
            txtDiaria = new TextBox();
            txtSeguro = new TextBox();
            txtEspecifico = new TextBox();
            cmbTipo = new ComboBox();
            lblModelo = new Label();
            lblDiaria = new Label();
            lblSeguro = new Label();
            lblTipo = new Label();
            lblEspecifico = new Label();
            btnSalvar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            dgvVeiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).BeginInit();
            SuspendLayout();

            lblModelo.AutoSize = true; lblModelo.Location = new Point(18, 18); lblModelo.Text = "Modelo:";
            txtModelo.Location = new Point(18, 40); txtModelo.Name = "txtModelo"; txtModelo.Size = new Size(310, 23); txtModelo.ReadOnly = false; txtModelo.Enabled = true;
            lblDiaria.AutoSize = true; lblDiaria.Location = new Point(18, 75); lblDiaria.Text = "Valor da diária:";
            txtDiaria.Location = new Point(18, 97); txtDiaria.Name = "txtDiaria"; txtDiaria.Size = new Size(310, 23);
            lblSeguro.AutoSize = true; lblSeguro.Location = new Point(18, 132); lblSeguro.Text = "Valor do seguro:";
            txtSeguro.Location = new Point(18, 154); txtSeguro.Name = "txtSeguro"; txtSeguro.Size = new Size(310, 23);
            lblTipo.AutoSize = true; lblTipo.Location = new Point(18, 189); lblTipo.Text = "Tipo:";
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList; cmbTipo.Items.AddRange(new object[] { "Carro", "Moto" }); cmbTipo.Location = new Point(18, 211); cmbTipo.Name = "cmbTipo"; cmbTipo.Size = new Size(310, 23); cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            lblEspecifico.AutoSize = true; lblEspecifico.Location = new Point(18, 246); lblEspecifico.Text = "Quantidade de portas:";
            txtEspecifico.Location = new Point(18, 268); txtEspecifico.Name = "txtEspecifico"; txtEspecifico.Size = new Size(310, 23);
            btnSalvar.Location = new Point(18, 310); btnSalvar.Name = "btnSalvar"; btnSalvar.Size = new Size(148, 34); btnSalvar.Text = "Cadastrar"; btnSalvar.Click += btnSalvar_Click;
            btnEditar.Location = new Point(180, 310); btnEditar.Name = "btnEditar"; btnEditar.Size = new Size(148, 34); btnEditar.Text = "Salvar alterações"; btnEditar.Click += btnEditar_Click;
            btnExcluir.Location = new Point(18, 354); btnExcluir.Name = "btnExcluir"; btnExcluir.Size = new Size(148, 34); btnExcluir.Text = "Excluir veículo"; btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Location = new Point(180, 354); btnLimpar.Name = "btnLimpar"; btnLimpar.Size = new Size(148, 34); btnLimpar.Text = "Novo / Limpar"; btnLimpar.Click += btnLimpar_Click;

            dgvVeiculos.AllowUserToAddRows = false; dgvVeiculos.AllowUserToDeleteRows = false; dgvVeiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvVeiculos.MultiSelect = false; dgvVeiculos.ReadOnly = true; dgvVeiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvVeiculos.RowHeadersVisible = false; dgvVeiculos.Location = new Point(350, 18); dgvVeiculos.Name = "dgvVeiculos"; dgvVeiculos.Size = new Size(650, 370); dgvVeiculos.CellClick += dgvVeiculos_CellClick;

            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1020, 415);
            Controls.Add(dgvVeiculos); Controls.Add(btnLimpar); Controls.Add(btnExcluir); Controls.Add(btnEditar); Controls.Add(btnSalvar); Controls.Add(txtEspecifico); Controls.Add(lblEspecifico); Controls.Add(cmbTipo); Controls.Add(lblTipo); Controls.Add(txtSeguro); Controls.Add(lblSeguro); Controls.Add(txtDiaria); Controls.Add(lblDiaria); Controls.Add(txtModelo); Controls.Add(lblModelo);
            Name = "Form1"; StartPosition = FormStartPosition.CenterScreen; Text = "Gerenciador de Veículos";
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).EndInit();
            ResumeLayout(false); PerformLayout();
        }

        private TextBox txtModelo;
        private TextBox txtDiaria;
        private TextBox txtSeguro;
        private TextBox txtEspecifico;
        private ComboBox cmbTipo;
        private Label lblModelo;
        private Label lblDiaria;
        private Label lblSeguro;
        private Label lblTipo;
        private Label lblEspecifico;
        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnLimpar;
        private DataGridView dgvVeiculos;
    }
}
