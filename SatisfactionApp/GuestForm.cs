using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace SatisfactionApp
{
    public partial class GuestForm : Form
    {
        public GuestForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        // КНОПКА ОСТАВИТЬ ОТЗЫВ
        private void btnSend_Click(object sender, EventArgs e)
        { 
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbCategory.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtText.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // отзыв и поля
            var review = new Review
            {
                Name = txtName.Text,
                Date = dtpDate.Value.ToString("yyyy-MM-dd"),
                Category = cmbCategory.SelectedItem.ToString(),
                Text = txtText.Text,
                Rating = (int)numRating.Value
            };

            List<Review> reviews = LoadReviews();
            reviews.Add(review);
            SaveReviews(reviews);

            MessageBox.Show("Спасибо! Ваш отзыв сохранен для компании Вкусхолод Крым.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtName.Clear();
            txtText.Clear();
            cmbCategory.SelectedIndex = -1;
            numRating.Value = 1;
        }
        //чтение джсон
        private List<Review> LoadReviews()
        {
            if (!File.Exists("reviews.json")) return new List<Review>();
            string json = File.ReadAllText("reviews.json");
            return JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
        }
        //сохранение
        private void SaveReviews(List<Review> reviews)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = JsonSerializer.Serialize(reviews, options);
            File.WriteAllText("reviews.json", json);
        }
        //КНОПКА ВЫЙТИ НА ГЛАВНУЮ
        private void btnBack_Click(object sender, EventArgs e)
        {
            
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }
    }
    //структура
    public class Review
    {
        public string Name { get; set; }
        public string Date { get; set; }
        public string Category { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
    }
}
    

