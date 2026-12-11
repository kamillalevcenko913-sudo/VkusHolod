using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace SatisfactionApp
{
    public partial class AdminForm : Form
    {
        private List<Review> reviews = new List<Review>(); 
        public AdminForm()
        {
            InitializeComponent();
            LoadData();
        }
        //загружает данные из ревьюджсон
        private void LoadData()
        {
            if (File.Exists("reviews.json"))
            {
                string json = File.ReadAllText("reviews.json");
                reviews = JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
            }
            UpdateGrid();
            CalculateStats();
        }

        private void UpdateGrid()
        {
            dgvReviews.DataSource = null;
            dgvReviews.DataSource = reviews;

            
            if (dgvReviews.Columns.Count > 0)
            {
                dgvReviews.Columns["Name"].HeaderText = "Клиент";
                dgvReviews.Columns["Date"].HeaderText = "Дата";
                dgvReviews.Columns["Category"].HeaderText = "Категория";
                dgvReviews.Columns["Text"].HeaderText = "Отзыв";
                dgvReviews.Columns["Rating"].HeaderText = "Оценка";
            }
        }
        
        private void CalculateStats()
        {
            if (reviews.Count == 0) //запрет деление на 0
            {
                lblStats.Text = "Отзывов пока нет."; 
                return;
            }

            double avg = reviews.Average(r => r.Rating);
            string stats = $"Всего отзывов: {reviews.Count}\nСредняя оценка: {avg:F2}\n\n";

            
            var categories = new[] { "Качество продукции", "Сервис и обслуживание", "Скорость доставки", "Работа сайта и ИТ" };
            foreach (var cat in categories)
            {
                var catReviews = reviews.Where(r => r.Category == cat).ToList();
                if (catReviews.Count > 0)
                    stats += $"{cat}: {catReviews.Average(r => r.Rating):F2} (отзывов: {catReviews.Count})\n";
                else
                    stats += $"{cat}: нет данных\n";
            }
            lblStats.Text = stats;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }
        //ТОЛЬКО КРИТИЧЕСКИЕ кнопка
        private void btnCritical_Click(object sender, EventArgs e)
        {
            var critical = reviews.Where(r => r.Rating <= 2).ToList();
            dgvReviews.DataSource = null;
            dgvReviews.DataSource = critical;
        }
        //показать все
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            UpdateGrid();
            CalculateStats();
        }

        //выйти 
        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void lblStats_Click(object sender, EventArgs e)
        {

        }
    }
}

