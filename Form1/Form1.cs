using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form1
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("https://localhost:7208/");
        }

        public class Book
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public int CategoryId { get; set; }
            public string Image { get; set; }
        }

        private async Task LoadData()
        {
            try
            {
                var response = await client.GetStringAsync("api/Book");
                var data = JsonConvert.DeserializeObject<List<Book>>(response);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối API: " + ex.Message);
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var response = await client.GetStringAsync(
                $"api/Book/search?keyword={txtSearch.Text}");

            var data = JsonConvert.DeserializeObject<List<Book>>(response);

            dataGridView1.DataSource = data;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var book = new
            {
                title = txtTitle.Text,
                author = txtAuthor.Text,
                categoryId = int.Parse(txtCategoryId.Text),
                image = "a.jpg"
            };

            var json = JsonConvert.SerializeObject(book);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync("api/Book", content);

            MessageBox.Show("Thêm thành công");
            await LoadData();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int id = int.Parse(
                dataGridView1.CurrentRow.Cells["Id"].Value.ToString());

            var book = new
            {
                title = txtTitle.Text,
                author = txtAuthor.Text,
                categoryId = int.Parse(txtCategoryId.Text),
                image = "a.jpg"
            };

            var json = JsonConvert.SerializeObject(book);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PutAsync($"api/Book/{id}", content);

            MessageBox.Show("Cập nhật thành công");
            await LoadData();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int id = int.Parse(
                dataGridView1.CurrentRow.Cells["Id"].Value.ToString());

            await client.DeleteAsync($"api/Book/{id}");

            MessageBox.Show("Xóa thành công");
            await LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            txtTitle.Text =
                dataGridView1.CurrentRow.Cells["Title"].Value.ToString();

            txtAuthor.Text =
                dataGridView1.CurrentRow.Cells["Author"].Value.ToString();

            txtCategoryId.Text =
                dataGridView1.CurrentRow.Cells["CategoryId"].Value.ToString();
        }
    }
}