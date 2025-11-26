using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ExtrusionResearch
{
    public partial class MaterialsManagerForm : Form
    {
        private ListBox listBoxMaterials;
        private TextBox txtName;
        private TextBox txtTd;
        private TextBox txtEd;
        private TextBox txtTauD;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClose;

        public MaterialsManagerForm()
        {
            InitializeComponent();
            LoadMaterials();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Управление материалами";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            CreateControls();

            this.ResumeLayout(false);
        }

        private void CreateControls()
        {
            int yPos = 20;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "УПРАВЛЕНИЕ МАТЕРИАЛАМИ";
            lblTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(150, yPos);
            lblTitle.Size = new Size(300, 25);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);
            yPos += 40;

            // Список материалов
            Label lblList = new Label();
            lblList.Text = "Существующие материалы:";
            lblList.Location = new Point(50, yPos);
            lblList.Size = new Size(200, 20);
            this.Controls.Add(lblList);
            yPos += 25;

            listBoxMaterials = new ListBox();
            listBoxMaterials.Location = new Point(50, yPos);
            listBoxMaterials.Size = new Size(250, 200);
            listBoxMaterials.SelectedIndexChanged += ListBoxMaterials_SelectedIndexChanged;
            this.Controls.Add(listBoxMaterials);
            yPos += 220;

            // Поля ввода
            Label lblInput = new Label();
            lblInput.Text = "Параметры материала:";
            lblInput.Font = new Font("Arial", 10, FontStyle.Bold);
            lblInput.Location = new Point(350, 65);
            lblInput.Size = new Size(200, 20);
            this.Controls.Add(lblInput);

            // Название
            Label lblName = new Label();
            lblName.Text = "Название:";
            lblName.Location = new Point(350, 95);
            lblName.Size = new Size(100, 20);
            this.Controls.Add(lblName);

            txtName = new TextBox();
            txtName.Location = new Point(450, 95);
            txtName.Size = new Size(120, 25);
            this.Controls.Add(txtName);

            // Td
            Label lblTd = new Label();
            lblTd.Text = "Td (°C):";
            lblTd.Location = new Point(350, 125);
            lblTd.Size = new Size(100, 20);
            this.Controls.Add(lblTd);

            txtTd = new TextBox();
            txtTd.Location = new Point(450, 125);
            txtTd.Size = new Size(120, 25);
            this.Controls.Add(txtTd);

            // Ed
            Label lblEd = new Label();
            lblEd.Text = "Ed (Дж/моль):";
            lblEd.Location = new Point(350, 155);
            lblEd.Size = new Size(100, 20);
            this.Controls.Add(lblEd);

            txtEd = new TextBox();
            txtEd.Location = new Point(450, 155);
            txtEd.Size = new Size(120, 25);
            this.Controls.Add(txtEd);

            // TauD
            Label lblTauD = new Label();
            lblTauD.Text = "τd (мин):";
            lblTauD.Location = new Point(350, 185);
            lblTauD.Size = new Size(100, 20);
            this.Controls.Add(lblTauD);

            txtTauD = new TextBox();
            txtTauD.Location = new Point(450, 185);
            txtTauD.Size = new Size(120, 25);
            this.Controls.Add(txtTauD);

            // Кнопки
            btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.Location = new Point(350, 230);
            btnAdd.Size = new Size(100, 30);
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnUpdate = new Button();
            btnUpdate.Text = "Обновить";
            btnUpdate.Location = new Point(470, 230);
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.Enabled = false;
            btnUpdate.Click += BtnUpdate_Click;
            this.Controls.Add(btnUpdate);

            btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Location = new Point(350, 270);
            btnDelete.Size = new Size(100, 30);
            btnDelete.Enabled = false;
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.Location = new Point(470, 270);
            btnClose.Size = new Size(100, 30);
            btnClose.Click += BtnClose_Click;
            this.Controls.Add(btnClose);

            // Предупреждение
            Label lblWarning = new Label();
            lblWarning.Text = "Внимание: Удаление материалов может повлиять на сохраненные исследования!";
            lblWarning.ForeColor = Color.Red;
            lblWarning.Location = new Point(50, 430);
            lblWarning.Size = new Size(500, 20);
            lblWarning.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblWarning);
        }

        private void LoadMaterials()
        {
            listBoxMaterials.Items.Clear();
            foreach (var material in MaterialManager.Materials)
            {
                listBoxMaterials.Items.Add(material);
            }
        }

        private void ListBoxMaterials_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxMaterials.SelectedItem is Material selectedMaterial)
            {
                txtName.Text = selectedMaterial.Name;
                txtTd.Text = selectedMaterial.DefaultTd.ToString();
                txtEd.Text = selectedMaterial.DefaultEd.ToString();
                txtTauD.Text = selectedMaterial.DefaultTauD.ToString();

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название материала!", "Ошибка");
                return;
            }

            if (!double.TryParse(txtTd.Text, out double td) ||
                !double.TryParse(txtEd.Text, out double ed) ||
                !double.TryParse(txtTauD.Text, out double tauD))
            {
                MessageBox.Show("Проверьте правильность числовых параметров!", "Ошибка");
                return;
            }

            MaterialManager.AddMaterial(txtName.Text.Trim(), td, ed, tauD);
            LoadMaterials();
            ClearForm();

            MessageBox.Show("Материал успешно добавлен!", "Успех");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (listBoxMaterials.SelectedItem is Material selectedMaterial)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название материала!", "Ошибка");
                    return;
                }

                if (!double.TryParse(txtTd.Text, out double td) ||
                    !double.TryParse(txtEd.Text, out double ed) ||
                    !double.TryParse(txtTauD.Text, out double tauD))
                {
                    MessageBox.Show("Проверьте правильность числовых параметров!", "Ошибка");
                    return;
                }

                // Обновляем материал
                selectedMaterial.Name = txtName.Text.Trim();
                selectedMaterial.DefaultTd = td;
                selectedMaterial.DefaultEd = ed;
                selectedMaterial.DefaultTauD = tauD;

                LoadMaterials();
                ClearForm();

                MessageBox.Show("Материал успешно обновлен!", "Успех");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxMaterials.SelectedItem is Material selectedMaterial)
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить материал '{selectedMaterial.Name}'?",
                                  "Подтверждение удаления",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    MaterialManager.RemoveMaterial(selectedMaterial);
                    LoadMaterials();
                    ClearForm();

                    MessageBox.Show("Материал успешно удален!", "Успех");
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtTd.Clear();
            txtEd.Clear();
            txtTauD.Clear();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            listBoxMaterials.ClearSelected();
        }
    }
}