using Newtonsoft.Json;
using System.IO;

namespace PG
{
    public partial class Main : Form
    {
        private List<SmartPhones> Phones = [];
        public Main()
        {
            InitializeComponent();
            LoadData();
            UpdateList();
        }

        public void SaveData()
        {
            string json = JsonConvert.SerializeObject(Phones, Formatting.Indented);
            File.WriteAllText("phones.json", json);
        }

        public void LoadData()
        {
            if (File.Exists("phones.json"))
            {
                string json = File.ReadAllText("phones.json");
                Phones = JsonConvert.DeserializeObject<List<SmartPhones>>(json) ?? [];
            }
            else
            {
                Phones = [];
            }
        }

        private void BtnAddPhone_Click(object sender, EventArgs e)
        {
            var form = new FormAddPhone();

            if (form.ShowDialog() == DialogResult.OK)
            {
                var phone = form.Phone;
                phone.Id = Phones.Max(p => p.Id) + 1;

                Phones.Add(phone);

                UpdateList();
                SaveData();
            }
        }

        void UpdateList()
        {
            listPhones.Items.Clear();
            foreach (var phone in Phones)
            {
                listPhones.Items.Add(phone.Brand + ", " + phone.Model);
            }
        }

        private void BtnModify_Click(object sender, EventArgs e)
        {
            int index = listPhones.SelectedIndex;
            if (index < 0 || index >= Phones.Count) return;
            var form = new FormAddPhone(Phones[index]);

            if (form.ShowDialog() == DialogResult.OK)
            {
                Phones[index] = form.Phone;
                UpdateList();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int index = listPhones.SelectedIndex;
            if (index < 0 || index >= Phones.Count) return;

            Phones.RemoveAt(index);
            SaveData();
            UpdateList();
        }


















        private void ListPhones_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
