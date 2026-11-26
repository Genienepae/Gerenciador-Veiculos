using System.Data;
using System.Globalization;

namespace Gerenciador_Veiculos
{
    public partial class Form1 : Form
    {
        private int idSelecionado = 0;
        private readonly VeiculoDAO dao = new VeiculoDAO();

        public Form1()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0;
            AtualizarRotulo();
            AtualizarBotoes();
            CarregarGrade();
        }

        private void CarregarGrade()
        {
            try
            {
                dgvVeiculos.DataSource = dao.ListarTodos();
                if (dgvVeiculos.Columns["id"] != null) dgvVeiculos.Columns["id"].Visible = false;
                DefinirCabecalho("modelo", "Modelo");
                DefinirCabecalho("tipo", "Tipo");
                DefinirCabecalho("valor_diaria", "Valor da diária");
                DefinirCabecalho("valor_seguro", "Valor do seguro");
                DefinirCabecalho("dado_especifico", "Portas / cilindradas");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível carregar a tabela. Confira o MySQL e o banco locadora_db.\n" + ex.Message,
                    "Conexão com o banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DefinirCabecalho(string coluna, string titulo)
        {
            if (dgvVeiculos.Columns[coluna] != null) dgvVeiculos.Columns[coluna].HeaderText = titulo;
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e) => AtualizarRotulo();
        private void AtualizarRotulo() =>
            lblEspecifico.Text = cmbTipo.SelectedItem != null && cmbTipo.SelectedItem.ToString() == "Carro"
                ? "Quantidade de portas:" : "Cilindradas:";

        private bool LerCampos(out Veiculo veiculo)
        {
            veiculo = null;
            string modelo = txtModelo.Text.Trim();
            if (modelo.Length == 0)
            {
                MessageBox.Show("Informe o modelo do veículo.", "Campo obrigatório", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModelo.Focus();
                return false;
            }
            if (!decimal.TryParse(txtDiaria.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal diaria) || diaria < 0)
            {
                MessageBox.Show("Informe um valor diário válido.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaria.Focus();
                return false;
            }
            if (!decimal.TryParse(txtSeguro.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal seguro) || seguro < 0)
            {
                MessageBox.Show("Informe um valor de seguro válido.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSeguro.Focus();
                return false;
            }
            if (!int.TryParse(txtEspecifico.Text, out int especifico) || especifico < 0)
            {
                MessageBox.Show("Informe um número válido para portas ou cilindradas.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEspecifico.Focus();
                return false;
            }

            veiculo = cmbTipo.SelectedItem.ToString() == "Carro"
                ? (Veiculo)new Carro(modelo, diaria, seguro, especifico)
                : new Moto(modelo, diaria, seguro, especifico);
            veiculo.Id = idSelecionado;
            return true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!LerCampos(out Veiculo veiculo)) return;
            try
            {
                dao.Inserir(veiculo);
                MessageBox.Show("Veículo cadastrado.", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrade();
            }
            catch (Exception ex) { MostrarErro("cadastrar", ex); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um veículo na tabela primeiro.", "Nenhum veículo selecionado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!LerCampos(out Veiculo veiculo)) return;
            try
            {
                dao.Atualizar(veiculo);
                MessageBox.Show("Alterações salvas.", "Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrade();
            }
            catch (Exception ex) { MostrarErro("atualizar", ex); }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um veículo na tabela primeiro.", "Nenhum veículo selecionado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Deseja excluir o veículo selecionado?", "Confirmar exclusão",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                dao.Excluir(idSelecionado);
                LimparCampos();
                CarregarGrade();
            }
            catch (Exception ex) { MostrarErro("excluir", ex); }
        }

        private void dgvVeiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvVeiculos.Rows[e.RowIndex];
            idSelecionado = Convert.ToInt32(row.Cells["id"].Value);
            txtModelo.Text = Convert.ToString(row.Cells["modelo"].Value);
            cmbTipo.SelectedItem = Convert.ToString(row.Cells["tipo"].Value);
            txtDiaria.Text = Convert.ToDecimal(row.Cells["valor_diaria"].Value).ToString(CultureInfo.CurrentCulture);
            txtSeguro.Text = Convert.ToDecimal(row.Cells["valor_seguro"].Value).ToString(CultureInfo.CurrentCulture);
            txtEspecifico.Text = Convert.ToString(row.Cells["dado_especifico"].Value);
            AtualizarRotulo();
            AtualizarBotoes();
        }

        private void btnLimpar_Click(object sender, EventArgs e) => LimparCampos();

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtModelo.Clear();
            txtModelo.ReadOnly = false;
            txtModelo.Enabled = true;
            txtDiaria.Clear();
            txtSeguro.Clear();
            txtEspecifico.Clear();
            cmbTipo.SelectedIndex = 0;
            dgvVeiculos.ClearSelection();
            AtualizarRotulo();
            AtualizarBotoes();
            txtModelo.Focus();
        }

        private void AtualizarBotoes()
        {
            bool editando = idSelecionado != 0;
            btnSalvar.Enabled = !editando;
            btnEditar.Enabled = editando;
            btnExcluir.Enabled = editando;
        }

        private static void MostrarErro(string acao, Exception ex) =>
            MessageBox.Show("Erro ao " + acao + ": " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
