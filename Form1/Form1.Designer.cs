using System.Windows.Forms;

namespace Form1
{
    partial class Form1
    {
        private TextBox txtSearch;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtCategoryId;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private DataGridView dataGridView1;
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblCategory;
        private Label lblSearch;

        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtCategoryId = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dataGridView1 = new DataGridView();
            lblTitle = new Label();
            lblAuthor = new Label();
            lblCategory = new Label();
            lblSearch = new Label();

            // txtSearch
            txtSearch.Location = new System.Drawing.Point(520, 30);
            txtSearch.Size = new System.Drawing.Size(200, 26);

            // btnSearch
            btnSearch.Location = new System.Drawing.Point(740, 30);
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;

            // txtTitle
            txtTitle.Location = new System.Drawing.Point(150, 80);

            // txtAuthor
            txtAuthor.Location = new System.Drawing.Point(150, 120);

            // txtCategoryId
            txtCategoryId.Location = new System.Drawing.Point(150, 160);

            // Labels
            lblTitle.Text = "Title";
            lblTitle.Location = new System.Drawing.Point(60, 80);

            lblAuthor.Text = "Author";
            lblAuthor.Location = new System.Drawing.Point(60, 120);

            lblCategory.Text = "CategoryId";
            lblCategory.Location = new System.Drawing.Point(60, 160);

            lblSearch.Text = "Search";
            lblSearch.Location = new System.Drawing.Point(450, 30);

            // Buttons
            btnLoad.Text = "Load";
            btnLoad.Location = new System.Drawing.Point(50, 220);
            btnLoad.Click += btnLoad_Click;

            btnAdd.Text = "Add";
            btnAdd.Location = new System.Drawing.Point(150, 220);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Update";
            btnUpdate.Location = new System.Drawing.Point(250, 220);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Delete";
            btnDelete.Location = new System.Drawing.Point(350, 220);
            btnDelete.Click += btnDelete_Click;

            // DataGrid
            dataGridView1.Location = new System.Drawing.Point(450, 80);
            dataGridView1.Size = new System.Drawing.Size(450, 300);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Form
            this.Text = "Book Manager";
            this.Size = new System.Drawing.Size(950, 450);

            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(txtTitle);
            this.Controls.Add(txtAuthor);
            this.Controls.Add(txtCategoryId);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(dataGridView1);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblAuthor);
            this.Controls.Add(lblCategory);
            this.Controls.Add(lblSearch);

            this.Load += Form1_Load;
        }
    }
}