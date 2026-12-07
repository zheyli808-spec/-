using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mouse.Shared;
using Mouse.Shared.DTO;
using Mouse.Shared.Events;

namespace Doog.WinForms
{
    public partial class Form1 : Form, IView
    {


        public event EventHandler<MouseViewEventArgs> CreateMouseRequested;
        public event EventHandler ShowAllMiceRequested;
        public event EventHandler<MouseViewEventArgs> FindMouseRequested;
        public event EventHandler<MouseViewEventArgs> UpdateMouseRequested;
        public event EventHandler<MouseViewEventArgs> DeleteMouseRequested;
        public event EventHandler<MouseViewEventArgs> FindByColorRequested;
        public event EventHandler ShowVaccinatedMiceRequested;
        public event EventHandler ShowAverageWeightRequested;

        public Form1()
        {
            InitializeComponent();


            cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColor.Items.Clear();
            cmbColor.Items.AddRange(new string[]
            {
             "Белый", "Серый", "Чёрный", "Коричневый",
             "Рыжый", "Красный", "Желтый"
            });

            if (cmbColor.Items.Count > 0)
                cmbColor.SelectedIndex = 0;

            dgvMice.ReadOnly = true;
            dgvMice.AllowUserToAddRows = false;
            dgvMice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMice.MultiSelect = false;
            dgvMice.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnFindId.Click += btnFindId_Click;
            btnFindColor.Click += btnFindColor_Click;
            btnVaccinated.Click += btnVaccinated_Click;
            btnShowAll.Click += btnShowAll_Click;
            btnAverageWeight.Click += btnAverageWeight_Click;

            dgvMice.SelectionChanged += dgvMice_SelectionChanged;

        }

        /// <summary>
        /// Проверяет введённые данные и отправляет запрос на создание мышки.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbColor.SelectedItem == null)
            {
                ShowMessage("Выберите цвет мышки.");
                return;
            }

            MouseDto mouse = new MouseDto
            {
                Name = txtName.Text.Trim(),
                Color = cmbColor.SelectedItem.ToString(),
                Age = (int)numAge.Value,
                Weight = (double)numWeight.Value,
                IsVaccinated = chkVaccinated.Checked
            };

            CreateMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs
                {
                    Mouse = mouse
                });
        }

        /// <summary>
        /// Проверяет введённые данные и отправляет запрос на обновление мышки.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                ShowMessage("Введите корректный ID мышки.");
                return;
            }

            if (cmbColor.SelectedItem == null)
            {
                ShowMessage("Выберите цвет мышки.");
                return;
            }

            MouseDto mouse = new MouseDto
            {
                ID = id,
                Name = txtName.Text.Trim(),
                Color = cmbColor.SelectedItem.ToString(),
                Age = (int)numAge.Value,
                Weight = (double)numWeight.Value,
                IsVaccinated = chkVaccinated.Checked
            };

            UpdateMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs
                {
                    Mouse = mouse,
                    ID = id
                });
        }

        /// <summary>
        /// Запрашивает подтверждение и отправляет запрос на удаление мышки по ID.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                ShowMessage("Введите корректный ID мышки.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Удалить выбранную мышку?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            DeleteMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs
                {
                    ID = id
                });
        }


        /// <summary>
        /// Отправляет запрос на вычисление и отображение среднего веса мышек.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnAverageWeight_Click(object sender, EventArgs e)
        {
            ShowAverageWeightRequested?.Invoke(this, EventArgs.Empty);
        }


        /// <summary>
        /// Очищает поля ввода формы, не изменяя данные в таблице.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        /// <summary>
        /// Проверяет введённый ID и отправляет запрос на поиск мышки.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnFindId_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                ShowMessage("Введите корректный ID.");
                return;
            }

            FindMouseRequested?.Invoke(
                this,
                new MouseViewEventArgs
                {
                    ID = id
                });
        }

        /// <summary>
        /// Отправляет запрос на поиск мышек выбранного цвета.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnFindColor_Click(object sender, EventArgs e)
        {
            if (cmbColor.SelectedItem == null)
            {
                ShowMessage("Выберите цвет.");
                return;
            }

            FindByColorRequested?.Invoke(
                this,
                new MouseViewEventArgs
                {
                    Color = cmbColor.SelectedItem.ToString()
                });
        }

        //// <summary>
        /// Отправляет запрос на отображение только привитых мышек.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnVaccinated_Click(object sender, EventArgs e)
        {
            ShowVaccinatedMiceRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Отправляет запрос на отображение всех мышек.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ShowAllMiceRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Заполняет поля формы данными выбранной в таблице мышки.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void dgvMice_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMice.CurrentRow == null ||
                dgvMice.CurrentRow.DataBoundItem == null)
                return;

            if (dgvMice.CurrentRow.DataBoundItem is MouseDto mouse)
                ShowMouse(mouse);
        }

        /// <summary>
        /// Очищает поля и сбрасывает выбор мышки.
        /// </summary>
        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();

            if (cmbColor.Items.Count > 0)
                cmbColor.SelectedIndex = 0;

            numAge.Value = numAge.Minimum;
            numWeight.Value = numWeight.Minimum;
            chkVaccinated.Checked = false;

            dgvMice.ClearSelection();
        }



        /// <summary>
        /// Обрабатывает нажатие на метку ID.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void lblId_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обрабатывает нажатие на метку цвета.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void lblColor_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обрабатывает нажатие на метку возраста.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void lblAge_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обрабатывает изменение значения веса.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void numWeight_ValueChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обрабатывает нажатие кнопки 7.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void button7_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обрабатывает дополнительное событие нажатия кнопки отображения всех мышек.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnShowAll_Click_1(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Обрабатывает нажатие на содержимое ячейки таблицы мышек.
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие.</param>
        /// <param name="e">Аргументы события, содержащие информацию о ячейке.</param>
        private void dgvMice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        /// <summary>
        /// Отображает список мышек в таблице.
        /// </summary>
        /// <param name="mice">Список мышек для отображения.</param>
        public void ShowMice(List<MouseDto> mice)
        {
            dgvMice.DataSource = null;
            dgvMice.DataSource = mice;
        }

        /// <summary>
        /// Отображает данные мышки в полях формы.
        /// </summary>
        /// <param name="mouse">Мышка, данные которой необходимо отобразить.</param>
        public void ShowMouse(MouseDto mouse)
        {
            if (mouse == null)
            {
                ShowMessage("Мышка не найдена.");
                return;
            }

            txtId.Text = mouse.ID.ToString();
            txtName.Text = mouse.Name;
            cmbColor.SelectedItem = mouse.Color;

            numAge.Value = Math.Min(
                numAge.Maximum,
                Math.Max(numAge.Minimum, mouse.Age));

            decimal weight = (decimal)mouse.Weight;

            numWeight.Value = Math.Min(
                numWeight.Maximum,
                Math.Max(numWeight.Minimum, weight));

            chkVaccinated.Checked = mouse.IsVaccinated;
        }

        /// <summary>
        /// Отображает сообщение пользователю.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        /// <summary>
        /// Отображает средний вес мышек в информационном окне.
        /// </summary>
        /// <param name="weight">Средний вес мышек в килограммах.</param>
        public void ShowAverageWeight(double weight)
        {
            MessageBox.Show(
                $"Средний вес мышек: {weight:F3} кг",
                "Средний вес",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

    }
}
