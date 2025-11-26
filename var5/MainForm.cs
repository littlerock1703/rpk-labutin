using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ScottPlot;
using Color = System.Drawing.Color;

namespace ExtrusionResearch
{
    public partial class MainForm : Form
    {
        private ResearchData researchData;
        private CalculationResult[,] results;

        public MainForm()
        {
            InitializeComponent();
            InitializeMaterials();
            InitializeDefaultValues();
            InitializeValidation();
            ApplyUserPermissions();
            UpdateUserInterface();
        }

        private void InitializeMaterials()
        {
            cbMaterial.DataSource = MaterialManager.Materials.ToList();
            cbMaterial.DisplayMember = "Name";
        }

        private void ApplyUserPermissions()
        {
            string roleText = Program.CurrentUserRole == UserRole.Administrator ?
                            "Администратор" : "Исследователь";

            this.Text = $"Исследование процесса экструзии - Вариант 5 - {Program.CurrentUsername} ({roleText})";

            userRoleLabel.Text = $"Роль: {roleText}";
            statusLabel.Text = $"Добро пожаловать, {Program.CurrentUsername}! Готов к работе.";

            // Настройка доступности функций для разных ролей
            if (Program.CurrentUserRole == UserRole.Researcher)
            {
                btnAnalyze.Enabled = false;
                btnAnalyze.Text = "Анализ (только для администратора)";
                btnAnalyze.BackColor = Color.LightGray;
                btnAnalyze.ForeColor = Color.Gray;
                btnManageMaterials.Enabled = false;
                btnManageMaterials.Visible = false;
                materialsToolStripMenuItem.Visible = false;
            }
            else if (Program.CurrentUserRole == UserRole.Administrator)
            {
                btnAnalyze.Enabled = true;
                btnAnalyze.Text = "Расширенный анализ";
                btnAnalyze.BackColor = SystemColors.Control;
                btnAnalyze.ForeColor = SystemColors.ControlText;
                btnManageMaterials.Enabled = true;
                btnManageMaterials.Visible = true;
                materialsToolStripMenuItem.Visible = true;
            }
        }

        private void UpdateUserInterface()
        {
            string roleText = Program.CurrentUserRole == UserRole.Administrator ?
                            "Администратор" : "Исследователь";
            userInfoToolStripMenuItem.Text = $"{Program.CurrentUsername} ({roleText})";
            userToolStripMenuItem.Text = $"{Program.CurrentUsername} ▼";
        }

        private void InitializeValidation()
        {
            txtVe.Validating += TextBox_Validating;
            txtQmin.Validating += TextBox_Validating;
            txtQmax.Validating += TextBox_Validating;
            txtDeltaQ.Validating += TextBox_Validating;
            txtTmin.Validating += TextBox_Validating;
            txtTmax.Validating += TextBox_Validating;
            txtDeltaT.Validating += TextBox_Validating;
            txtTd.Validating += TextBox_Validating;
            txtEd.Validating += TextBox_Validating;
            txtTauD.Validating += TextBox_Validating;
        }

        private void TextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string text = textBox.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                errorProvider.SetError(textBox, "Поле не может быть пустым");
                return;
            }

            string normalizedText = text.Replace('.', ',');
            if (!double.TryParse(normalizedText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out _) &&
                !double.TryParse(normalizedText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out _))
            {
                errorProvider.SetError(textBox, "Введите корректное число (например: 0.5 или 0,5)");
            }
            else
            {
                errorProvider.SetError(textBox, "");
            }
        }

        private void InitializeDefaultValues()
        {
            txtVe.Text = "80";
            txtQmin.Text = "10";
            txtQmax.Text = "20";
            txtDeltaQ.Text = "0,5";
            txtTmin.Text = "150";
            txtTmax.Text = "180";
            txtDeltaT.Text = "2";

            // Значения по умолчанию будут установлены при выборе материала
            if (cbMaterial.SelectedItem is Material selectedMaterial)
            {
                UpdateMaterialParameters(selectedMaterial);
            }
        }

        private void cbMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMaterial.SelectedItem is Material selectedMaterial)
            {
                UpdateMaterialParameters(selectedMaterial);
            }
        }

        private void UpdateMaterialParameters(Material material)
        {
            txtTd.Text = material.DefaultTd.ToString();
            txtEd.Text = material.DefaultEd.ToString();
            txtTauD.Text = material.DefaultTauD.ToString();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                statusLabel.Text = "Выполняется расчет...";

                if (!IsFormValid())
                {
                    MessageBox.Show("Исправьте ошибки ввода данных перед расчетом", "Ошибка валидации");
                    statusLabel.Text = "Ошибка валидации данных";
                    return;
                }

                researchData = new ResearchData
                {
                    Material = (Material)cbMaterial.SelectedItem,
                    Ve = ParseDouble(txtVe.Text),
                    Qmin = ParseDouble(txtQmin.Text),
                    Qmax = ParseDouble(txtQmax.Text),
                    DeltaQ = ParseDouble(txtDeltaQ.Text),
                    Tmin = ParseDouble(txtTmin.Text),
                    Tmax = ParseDouble(txtTmax.Text),
                    DeltaT = ParseDouble(txtDeltaT.Text),
                    Td = ParseDouble(txtTd.Text),
                    Ed = ParseDouble(txtEd.Text),
                    TauD = ParseDouble(txtTauD.Text)
                };

                if (researchData.Qmin >= researchData.Qmax || researchData.Tmin >= researchData.Tmax)
                {
                    MessageBox.Show("Минимальные значения должны быть меньше максимальных!", "Ошибка данных");
                    statusLabel.Text = "Ошибка: неверные диапазоны данных";
                    return;
                }

                if (researchData.DeltaQ <= 0 || researchData.DeltaT <= 0)
                {
                    MessageBox.Show("Шаги изменения должны быть больше нуля!", "Ошибка данных");
                    statusLabel.Text = "Ошибка: неверные шаги изменения";
                    return;
                }

                CalculateResults();
                DisplayResults();
                UpdateCharts();

                statusLabel.Text = "Расчет успешно завершен";
                MessageBox.Show("Расчет завершен успешно!", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Ошибка при выполнении расчета";
                MessageBox.Show($"Ошибка при расчетах: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsFormValid()
        {
            foreach (Control control in tabPage1.Controls)
            {
                if (control is TextBox textBox && !string.IsNullOrEmpty(errorProvider.GetError(textBox)))
                {
                    return false;
                }
            }
            return true;
        }

        private double ParseDouble(string text)
        {
            text = text.Replace('.', ',');

            if (double.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out double result))
            {
                return result;
            }

            if (double.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            throw new FormatException($"Неверный формат числа: '{text}'");
        }

        private void CalculateResults()
        {
            int qSteps = (int)((researchData.Qmax - researchData.Qmin) / researchData.DeltaQ) + 1;
            int tSteps = (int)((researchData.Tmax - researchData.Tmin) / researchData.DeltaT) + 1;

            results = new CalculationResult[tSteps, qSteps];

            for (int i = 0; i < tSteps; i++)
            {
                double temperature = researchData.Tmin + i * researchData.DeltaT;

                for (int j = 0; j < qSteps; j++)
                {
                    double flowRate = researchData.Qmin + j * researchData.DeltaQ;

                    double id = MathModel.CalculateDegradationIndex(
                        flowRate, temperature, researchData.Ve, researchData.TauD,
                        researchData.Td, researchData.Ed);

                    results[i, j] = new CalculationResult
                    {
                        FlowRate = flowRate,
                        Temperature = temperature,
                        DegradationIndex = id
                    };
                }
            }
        }

        private void DisplayResults()
        {
            try
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                sb.AppendLine("ТАБЛИЦА РЕЗУЛЬТАТОВ РАСЧЕТА");
                sb.AppendLine("==============================");
                sb.AppendLine($"Материал: {researchData.Material.Name}");
                sb.AppendLine($"Пользователь: {Program.CurrentUsername}");
                sb.AppendLine($"Дата расчета: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine($"Диапазон расходов: {researchData.Qmin} - {researchData.Qmax} л/мин");
                sb.AppendLine($"Диапазон температур: {researchData.Tmin} - {researchData.Tmax} °C");
                sb.AppendLine();

                sb.Append("Расход\\Температура".PadRight(15));

                int tSteps = results.GetLength(0);
                for (int i = 0; i < tSteps; i++)
                {
                    double temperature = researchData.Tmin + i * researchData.DeltaT;
                    sb.Append($"{temperature}°C".PadRight(12));
                }
                sb.AppendLine();

                sb.Append(new string('-', 15 + tSteps * 12));
                sb.AppendLine();

                int qSteps = results.GetLength(1);
                for (int j = 0; j < qSteps; j++)
                {
                    double flowRate = researchData.Qmin + j * researchData.DeltaQ;
                    sb.Append($"{flowRate:F1} л/мин".PadRight(15));

                    for (int i = 0; i < tSteps; i++)
                    {
                        sb.Append(results[i, j].DegradationIndex.ToString("F4").PadRight(12));
                    }
                    sb.AppendLine();
                }

                sb.AppendLine();
                sb.AppendLine("СТАТИСТИКА:");
                var stats = CalculateStatistics();
                sb.AppendLine($"Минимальный индекс деструкции: {stats.min:F4}%");
                sb.AppendLine($"Максимальный индекс деструкции: {stats.max:F4}%");
                sb.AppendLine($"Средний индекс деструкции: {stats.avg:F4}%");

                sb.AppendLine();
                sb.AppendLine($"РАСЧЕТ ВЫПОЛНЕН: {Program.CurrentUsername}");
                sb.AppendLine($"РОЛЬ: {(Program.CurrentUserRole == UserRole.Administrator ? "Администратор" : "Исследователь")}");

                textBoxResults.Text = sb.ToString();
                tabControl.SelectedTab = tabPage2;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения результатов: {ex.Message}");
            }
        }

        private (double min, double max, double avg) CalculateStatistics()
        {
            double min = double.MaxValue;
            double max = double.MinValue;
            double sum = 0;
            int count = 0;

            foreach (var result in results)
            {
                if (result.DegradationIndex < min) min = result.DegradationIndex;
                if (result.DegradationIndex > max) max = result.DegradationIndex;
                sum += result.DegradationIndex;
                count++;
            }

            return (min, max, sum / count);
        }

        private void UpdateCharts()
        {
            UpdateTemperatureChart();
            UpdateFlowRateChart();
        }

        private void UpdateTemperatureChart()
        {
            formsPlot1.Plot.Clear();

            int qSteps = results.GetLength(1);
            int tSteps = results.GetLength(0);

            // Выбираем 3 различных расхода для отображения
            int[] selectedIndices = { 0, qSteps / 2, qSteps - 1 };

            foreach (int j in selectedIndices)
            {
                double[] temperatures = new double[tSteps];
                double[] degradationIndices = new double[tSteps];

                for (int i = 0; i < tSteps; i++)
                {
                    temperatures[i] = results[i, j].Temperature;
                    degradationIndices[i] = results[i, j].DegradationIndex;
                }

                double flowRate = researchData.Qmin + j * researchData.DeltaQ;

                var scatter = formsPlot1.Plot.Add.Scatter(temperatures, degradationIndices);
                scatter.Label = $"Q = {flowRate:F1} л/мин";
                scatter.MarkerSize = 5;
                scatter.LineWidth = 2;
            }

            formsPlot1.Plot.Axes.AutoScale();
            formsPlot1.Plot.Title("Зависимость индекса деструкции от температуры");
            formsPlot1.Plot.XLabel("Температура, T (°C)");
            formsPlot1.Plot.YLabel("Индекс деструкции, Id (%)");
            formsPlot1.Plot.ShowLegend();
            formsPlot1.Refresh();
        }

        private void UpdateFlowRateChart()
        {
            formsPlot2.Plot.Clear();

            int qSteps = results.GetLength(1);
            int tSteps = results.GetLength(0);

            // Выбираем 3 различных температуры для отображения
            int[] selectedIndices = { 0, tSteps / 2, tSteps - 1 };

            foreach (int i in selectedIndices)
            {
                double[] flowRates = new double[qSteps];
                double[] degradationIndices = new double[qSteps];

                for (int j = 0; j < qSteps; j++)
                {
                    flowRates[j] = results[i, j].FlowRate;
                    degradationIndices[j] = results[i, j].DegradationIndex;
                }

                double temperature = researchData.Tmin + i * researchData.DeltaT;

                var scatter = formsPlot2.Plot.Add.Scatter(flowRates, degradationIndices);
                scatter.Label = $"T = {temperature}°C";
                scatter.MarkerSize = 5;
                scatter.LineWidth = 2;
            }

            formsPlot2.Plot.Axes.AutoScale();
            formsPlot2.Plot.Title("Зависимость индекса деструкции от расхода");
            formsPlot2.Plot.XLabel("Расход потока, Q (л/мин)");
            formsPlot2.Plot.YLabel("Индекс деструкции, Id (%)");
            formsPlot2.Plot.ShowLegend();
            formsPlot2.Refresh();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (results == null)
            {
                MessageBox.Show("Сначала выполните расчет!");
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt|All files (*.*)|*.*";
                saveDialog.FileName = $"результаты_исследования_{researchData.Material.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(saveDialog.FileName);
                }
            }
        }

        private void ExportToCsv(string filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine($"Материал;{researchData.Material.Name}");
                    writer.WriteLine($"Пользователь;{Program.CurrentUsername}");
                    writer.WriteLine($"Дата расчета;{DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine($"Диапазон расходов;{researchData.Qmin} - {researchData.Qmax} л/мин");
                    writer.WriteLine($"Диапазон температур;{researchData.Tmin} - {researchData.Tmax} °C");
                    writer.WriteLine();

                    writer.Write("Расход Q (л/мин);");

                    int tSteps = results.GetLength(0);
                    for (int i = 0; i < tSteps; i++)
                    {
                        writer.Write($"{results[i, 0].Temperature}°C;");
                    }
                    writer.WriteLine();

                    int qSteps = results.GetLength(1);
                    for (int j = 0; j < qSteps; j++)
                    {
                        writer.Write(results[0, j].FlowRate.ToString("F1") + ";");

                        for (int i = 0; i < tSteps; i++)
                        {
                            // Убраны 3 цифры после запятой - оставляем только 1
                            writer.Write(results[i, j].DegradationIndex.ToString("F1") + ";");
                        }
                        writer.WriteLine();
                    }
                }

                statusLabel.Text = $"Данные экспортированы в: {Path.GetFileName(filePath)}";
                MessageBox.Show($"Данные успешно экспортированы в файл:\n{filePath}",
                              "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Ошибка при экспорте данных";
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (Program.CurrentUserRole != UserRole.Administrator)
            {
                MessageBox.Show("Функция расширенного анализа доступна только администраторам!\n\n" +
                              "Исследователи могут выполнять базовые расчеты и экспорт данных.",
                              "Ограничение доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (results == null)
            {
                MessageBox.Show("Сначала выполните расчет!");
                return;
            }

            try
            {
                statusLabel.Text = "Выполняется расширенный анализ...";

                double maxId = double.MinValue;
                double minId = double.MaxValue;
                CalculationResult maxResult = null;
                CalculationResult minResult = null;

                foreach (var result in results)
                {
                    if (result.DegradationIndex > maxId)
                    {
                        maxId = result.DegradationIndex;
                        maxResult = result;
                    }
                    if (result.DegradationIndex < minId)
                    {
                        minId = result.DegradationIndex;
                        minResult = result;
                    }
                }

                string analysis = $"РАСШИРЕННЫЙ АНАЛИЗ РЕЗУЛЬТАТОВ\n" +
                                $"Выполнил: {Program.CurrentUsername} (Администратор)\n" +
                                $"Дата: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n\n" +
                                $"МАКСИМАЛЬНАЯ ДЕСТРУКЦИЯ:\n" +
                                $"Индекс: {maxId:F4}%\n" +
                                $"При: Q = {maxResult.FlowRate:F1} л/мин, T = {maxResult.Temperature}°C\n\n" +
                                $"МИНИМАЛЬНАЯ ДЕСТРУКЦИЯ:\n" +
                                $"Индекс: {minId:F4}%\n" +
                                $"При: Q = {minResult.FlowRate:F1} л/мин, T = {minResult.Temperature}°C\n\n" +
                                $"ОПТИМАЛЬНЫЕ РЕКОМЕНДАЦИИ:\n" +
                                $"Для минимизации деструкции используйте:\n" +
                                $"• Максимальный расход (Q ≈ {researchData.Qmax} л/мин)\n" +
                                $"• Минимальную температуру (T ≈ {researchData.Tmin}°C)\n\n" +
                                $"ЭФФЕКТИВНОСТЬ ОПТИМИЗАЦИИ:\n" +
                                $"Снижение деструкции: {maxId - minId:F4}%";

                MessageBox.Show(analysis, "Расширенный анализ - Только для администратора",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                statusLabel.Text = "Расширенный анализ завершен";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Ошибка при выполнении анализа";
                MessageBox.Show($"Ошибка при анализе: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageMaterials_Click(object sender, EventArgs e)
        {
            OpenMaterialsManager();
        }

        private void manageMaterialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenMaterialsManager();
        }

        private void OpenMaterialsManager()
        {
            if (Program.CurrentUserRole != UserRole.Administrator)
            {
                MessageBox.Show("Управление материалами доступно только администраторам!",
                              "Ограничение доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MaterialsManagerForm materialsForm = new MaterialsManagerForm())
            {
                materialsForm.ShowDialog();
                // Обновляем список материалов после закрытия формы
                InitializeMaterials();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти из программы?", "Подтверждение выхода",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string aboutText = $"Исследование процесса экструзии - Вариант 5\n\n" +
                             $"Версия: 1.0\n" +
                             $"Текущий пользователь: {Program.CurrentUsername}\n" +
                             $"Роль: {(Program.CurrentUserRole == UserRole.Administrator ? "Администратор" : "Исследователь")}\n\n" +
                             $"Функции:\n" +
                             $"• Расчет индекса термической деструкции\n" +
                             $"• Визуализация результатов\n" +
                             $"• Экспорт данных\n" +
                             $"• Система авторизации пользователей\n" +
                             $"• Управление материалами (для администраторов)\n\n" +
                             $"Разработано для учебных целей";

            MessageBox.Show(aboutText, "О программе",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void changeUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите сменить пользователя?\n\nТекущие несохраненные данные будут потеряны.",
                              "Смена пользователя",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();

                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        Application.Restart();
                        return;
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
            }
        }

        private void ResetForm()
        {
            results = null;
            researchData = null;
            textBoxResults.Clear();
            formsPlot1.Plot.Clear();
            formsPlot2.Plot.Clear();
            formsPlot1.Refresh();
            formsPlot2.Refresh();
            statusLabel.Text = "Готов к работе - пользователь изменен";
            tabControl.SelectedTab = tabPage1;
        }
    }
}