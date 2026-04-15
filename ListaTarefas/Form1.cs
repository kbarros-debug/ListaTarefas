namespace ListaTarefas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void form1_Load(object sender, EventArgs e)
        {
            CarregarLista();
        }
        private void bntAdicionartarefa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTarefa.Text))
            {
                MessageBox.Show("Digite uma tarefa para adicionar.");
                return;
            }
            string Tarefa = txtTarefa.Text;
            listbox1.Items.Add(Tarefa);
            txtTarefa.Clear();
            CarregarLista();
        }
        private void bntRemoverTarefa_Click(object sender, EventArgs e)
        {
            if (listbox1.SelectedIndex != -1)
            {
                listbox1.Items.RemoveAt(listbox1.SelectedIndex);
                SalvarContatos();
            }
            else
            {
                MessageBox.Show("selecione um uma Tarefa");
            }
        }
        private void SalvarContatos()
        {
            var linhas = new string[listbox1.Items.Count];
            for (int i = 0; i < listbox1.Items.Count; i++)
            {
                linhas[i] = listbox1.Items[i].ToString();
            } File.WriteAllLines("tarefas.txt", linhas);
        }
    }private void CarregarLista()
        {
            if (File.Exists("tarefas.txt"))
            {
                string[] linhas = File.ReadAllLines("tarefas.txt");
                listbox1.Items.Clear();
            }
        }
}
