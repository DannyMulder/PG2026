namespace PG
{
    public partial class FormAddPhone : Form
    {
        public SmartPhones Phone { get; set; }

        public FormAddPhone()
        {
            InitializeComponent();
        }

        public FormAddPhone(SmartPhones phone) : this()
        {
            this.Text = "Edit phone";
            Phone = phone;
            TxtBrand.Text = phone.Brand;
            TxtModel.Text = phone.Model;
            TxtSize.Text = phone.Size.ToString();
            TxtPrice.Text = phone.Price.ToString();
            TxtStock.Text = phone.Stock.ToString();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            string brand = TxtBrand.Text;
            string model = TxtModel.Text;
            int size = int.TryParse(TxtSize.Text, out size) ? size : -1;
            float price = float.TryParse(TxtPrice.Text, out price) ? price : -1;
            int stock = int.TryParse(TxtStock.Text, out stock) ? stock : -1;

            if (brand == "" || model == "")
            {
                MessageBox.Show("Brand and model cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (size <= -1 || price <= -1 || stock <= -1)
            {
                if (size <= -1) WrongInput(TxtSize);
                else ReturnToDefault(TxtSize);

                if (price <= -1) WrongInput(TxtPrice);
                else ReturnToDefault(TxtPrice);

                if (stock <= -1) WrongInput(TxtStock);
                else ReturnToDefault(TxtStock);

                return;
            }

            Phone = new(0, brand, model, size, price, stock);

            this.DialogResult = DialogResult.OK;
            Close();
        }

        static void WrongInput(TextBox textBox)
        {
            textBox.BackColor = Color.Red;
            textBox.PlaceholderText = "Please enter a valid number";
            textBox.ForeColor = Color.White;
        }

        static void ReturnToDefault(TextBox textBox)
        {
            textBox.BackColor = SystemColors.Window;
            textBox.PlaceholderText = "";
            textBox.ForeColor = SystemColors.WindowText;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }






















        private void FormAddPhone_Load(object sender, EventArgs e)
        {

        }

        private void TxtStock_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
