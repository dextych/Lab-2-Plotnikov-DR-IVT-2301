using System;
using System.Drawing;
using System.Windows.Forms;
using PhoneApp.Models;
using PhoneApp.Repositories.PhoneRepository;
using PhoneApp.Repositories.SmartphoneRepository;
using PhoneApp.Repositories.ButtonPhoneRepository;
using PhoneApp.Classes;
using System.Collections.Generic;

namespace PhoneApp
{
    public partial class Form1 : Form
    {
        private DataGridView dgvPhones;
        private GroupBox gbDetails;
        private GroupBox gbActions;
        private RichTextBox rtbInfo;
        private TextBox txtModel, txtNumber, txtBalance, txtSpecific;
        private ComboBox cmbType, cmbContentType;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnRefresh, btnCopyPhone;
        private Button btnInstallApp, btnUseInternet, btnTypeText, btnSaveContact, btnShowInfo, btnBaseMethod, btnGetContacts;
        private Label lblStatus;
        private List<Phone> phonesList;
        private BindingSource bindingSource;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
            CheckDatabase();
            LoadData();
        }

        private void CreateControls()
        {
            this.Text = "Управление мобильными телефонами";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            //Таблица телефонов (DataGridView)
            dgvPhones = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(600, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvPhones.SelectionChanged += DgvPhones_SelectionChanged;

            // Группа для деталей телефона
            gbDetails = new GroupBox
            {
                Text = "Детали телефона",
                Location = new Point(620, 10),
                Size = new Size(450, 200),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Поля ввода
            Label lblModel = new Label { Text = "Модель:", Location = new Point(10, 30), Size = new Size(80, 25) };
            txtModel = new TextBox { Location = new Point(100, 30), Size = new Size(330, 25) };

            Label lblNumber = new Label { Text = "Номер:", Location = new Point(10, 65), Size = new Size(80, 25) };
            txtNumber = new TextBox { Location = new Point(100, 65), Size = new Size(330, 25) };

            Label lblBalance = new Label { Text = "Баланс (руб):", Location = new Point(10, 100), Size = new Size(80, 25) };
            txtBalance = new TextBox { Location = new Point(100, 100), Size = new Size(330, 25), Text = "0" };

            Label lblType = new Label { Text = "Тип телефона:", Location = new Point(10, 135), Size = new Size(80, 25) };
            cmbType = new ComboBox { Location = new Point(100, 135), Size = new Size(330, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Смартфон", "Кнопочный телефон" });
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += CmbType_SelectedIndexChanged;

            Label lblSpecific = new Label { Text = "Трафик (МБ):", Location = new Point(10, 170), Size = new Size(80, 25) };
            txtSpecific = new TextBox { Location = new Point(100, 170), Size = new Size(330, 25), Text = "5000" };

            gbDetails.Controls.AddRange(new Control[] { lblModel, txtModel, lblNumber, txtNumber,
                lblBalance, txtBalance, lblType, cmbType, lblSpecific, txtSpecific });

            // Кнопки CRUD
            btnAdd = new Button { Text = "Добавить", Location = new Point(620, 220), Size = new Size(90, 35), BackColor = Color.LightGreen };
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button { Text = "Обновить", Location = new Point(720, 220), Size = new Size(90, 35), BackColor = Color.LightYellow };
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Удалить", Location = new Point(820, 220), Size = new Size(90, 35), BackColor = Color.LightCoral };
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button { Text = "Очистить", Location = new Point(920, 220), Size = new Size(90, 35) };
            btnClear.Click += BtnClear_Click;

            // Кнопка обновления списка из БД
            btnRefresh = new Button { Text = "Обновить список", Location = new Point(1020, 220), Size = new Size(100, 35), BackColor = Color.LightGray };
            btnRefresh.Click += BtnRefresh_Click;

            // Группа для действий
            gbActions = new GroupBox
            {
                Text = "Действия с телефоном",
                Location = new Point(620, 270),
                Size = new Size(460, 210),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Для смартфона
            btnInstallApp = new Button { Text = "Установить приложение", Location = new Point(10, 30), Size = new Size(200, 35), BackColor = Color.LightBlue };
            btnInstallApp.Click += BtnInstallApp_Click;

            // Кнопка для копирования телефона
            btnCopyPhone = new Button { Text = "Копировать телефон", Location = new Point(880, 295), Size = new Size(75, 25), BackColor = Color.LightCyan };
            btnCopyPhone.Click += BtnCopyPhone_Click;

            Label lblContent = new Label { Text = "Тип контента:", Location = new Point(10, 80), Size = new Size(100, 25) };
            cmbContentType = new ComboBox { Location = new Point(120, 80), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbContentType.Items.AddRange(new object[] { "текст (x0.5)", "аудио (x1.5)", "видео (x3.0)" });
            cmbContentType.SelectedIndex = 0;

            // Кнопка получения контактов кнопочного телефона
            btnGetContacts = new Button { Text = "Показать контакты", Location = new Point(980, 295), Size = new Size(75, 25), BackColor = Color.LightYellow };
            btnGetContacts.Click += BtnGetContacts_Click;
            btnGetContacts.Enabled = false;  // по умолчанию выключена

            btnUseInternet = new Button { Text = "Использовать интернет", Location = new Point(250, 75), Size = new Size(180, 35), BackColor = Color.LightBlue };
            btnUseInternet.Click += BtnUseInternet_Click;

            // Для кнопочного телефона
            btnTypeText = new Button { Text = "Набрать текст", Location = new Point(10, 130), Size = new Size(200, 35), BackColor = Color.LightSalmon, Enabled = false };
            btnTypeText.Click += BtnTypeText_Click;

            btnSaveContact = new Button { Text = "Сохранить контакт", Location = new Point(220, 130), Size = new Size(200, 35), BackColor = Color.LightSalmon, Enabled = false };
            btnSaveContact.Click += BtnSaveContact_Click;

            btnShowInfo = new Button { Text = "Подробная информация", Location = new Point(10, 175), Size = new Size(200, 35) };
            btnShowInfo.Click += BtnShowInfo_Click;

            // Кнопка базового метода Phone
            btnBaseMethod = new Button { Text = "Проверить баланс (Phone)", Location = new Point(840, 445), Size = new Size(180, 35) };
            btnBaseMethod.Click += BtnBaseMethod_Click;            

            gbActions.Controls.AddRange(new Control[] { btnInstallApp, lblContent, cmbContentType, btnUseInternet,
                btnTypeText, btnSaveContact, btnShowInfo });

            // Область для вывода информации 
            rtbInfo = new RichTextBox
            {
                Location = new Point(10, 420),
                Size = new Size(1060, 200),
                ReadOnly = true,
                BackColor = Color.LightGray,
                Font = new Font("Consolas", 10)
            };

            //Строка статуса
            lblStatus = new Label
            {
                Text = "Готов к работе",
                Location = new Point(10, 630),
                Size = new Size(1060, 25),
                BackColor = Color.LightGray,
                Padding = new Padding(5)
            };

            // Добавляем все на форму
            this.Controls.Add(btnGetContacts);
            this.Controls.Add(btnCopyPhone);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnBaseMethod);
            this.Controls.Add(dgvPhones);
            this.Controls.Add(gbDetails);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClear);
            this.Controls.Add(gbActions);
            this.Controls.Add(rtbInfo);
            this.Controls.Add(lblStatus);
        }

        private void CheckDatabase()
        {
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных!\n\nПроверьте:\n1. Запущен ли PostgreSQL\n2. Правильный пароль в DatabaseHelper.cs",
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
            DatabaseInitializer.CreateTablesIfNotExists();
        }

        private void LoadData()
        {
            phonesList = new List<Phone>();
            var phoneRecords = PhoneReadAll.GetAll();

            foreach (var record in phoneRecords)
            {
                if (record.type == "smartphone")
                {
                    var sp = SmartphoneRead.GetById(record.id, record.model, record.number, record.balance);
                    phonesList.Add(sp);
                }
                else if (record.type == "buttonphone")
                {
                    var bp = ButtonPhoneRead.GetById(record.id, record.model, record.number, record.balance);
                    phonesList.Add(bp);
                }
            }

            bindingSource = new BindingSource();
            bindingSource.DataSource = phonesList;
            dgvPhones.DataSource = bindingSource;

            // Настройка колонок DataGridView
            if (dgvPhones.Columns.Contains("Id"))
                dgvPhones.Columns["Id"].Visible = false;

            if (dgvPhones.Columns.Contains("Model"))
                dgvPhones.Columns["Model"].HeaderText = "Модель";

            if (dgvPhones.Columns.Contains("Number"))
                dgvPhones.Columns["Number"].HeaderText = "Номер";

            if (dgvPhones.Columns.Contains("Balance"))
                dgvPhones.Columns["Balance"].HeaderText = "Баланс (руб)";

            lblStatus.Text = $"Загружено телефонов: {phonesList.Count}";
            Log($"Загружено {phonesList.Count} телефонов из БД");
        }

        private void Log(string message)
        {
            rtbInfo.AppendText($"{DateTime.Now:HH:mm:ss} - {message}{Environment.NewLine}");
            rtbInfo.ScrollToCaret();
        }

        private void DgvPhones_SelectionChanged(object sender, EventArgs e)
        {
            if (bindingSource.Current is Phone phone)
            {
                txtModel.Text = phone.Model;
                txtNumber.Text = phone.Number;
                txtBalance.Text = phone.Balance.ToString();

                if (phone is Smartphone sp)
                {
                    cmbType.SelectedItem = "Смартфон";
                    txtSpecific.Text = sp.InternetTraffic.ToString();
                    lblStatus.Text = $"Выбран смартфон: {sp.Model} | Трафик: {sp.InternetTraffic} МБ | Приложений: {sp.InstalledApps.Count}";

                    // Включаем кнопки для смартфона
                    btnInstallApp.Enabled = true;
                    btnUseInternet.Enabled = true;
                    btnTypeText.Enabled = false;
                    btnSaveContact.Enabled = false;
                    btnGetContacts.Enabled = false;
                }
                else if (phone is ButtonPhone bp)
                {
                    cmbType.SelectedItem = "Кнопочный телефон";
                    txtSpecific.Text = bp.MaxContacts.ToString();
                    lblStatus.Text = $"Выбран кнопочный телефон: {bp.Model} | Контактов: {bp.Contacts.Count}/{bp.MaxContacts}";

                    // Включаем кнопки для кнопочного телефона
                    btnInstallApp.Enabled = false;
                    btnUseInternet.Enabled = false;
                    btnTypeText.Enabled = true;
                    btnSaveContact.Enabled = true;
                    btnGetContacts.Enabled = true;
                }
            }
        }

        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbType.SelectedItem.ToString() == "Смартфон")
            {
                txtSpecific.Text = "5000";
            }
            else
            {
                txtSpecific.Text = "50";
            }
        }

        private void BtnCopyPhone_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Phone selectedPhone)
            {
                try
                {
                    if (selectedPhone is Smartphone originalSp)
                    {
                        // Используем конструктор копирования
                        Smartphone copySp = new Smartphone(originalSp);

                        // Меняем номер и модель, чтобы не было конфликта уникальности
                        copySp.Number = originalSp.Number + "_copy";

                        // Сохраняем в БД
                        int id = PhoneCreate.Create(copySp, "smartphone");
                        SmartphoneCreate.Create(id, copySp);

                        Log($"Создана копия смартфона: {copySp.Model}");
                        MessageBox.Show($"Смартфон скопирован!\nНовая модель: {copySp.Model}\nНовый номер: {copySp.Number}",
                            "Копирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (selectedPhone is ButtonPhone originalBp)
                    {
                        // Используем конструктор копирования
                        ButtonPhone copyBp = new ButtonPhone(originalBp);

                        // Меняем номер и модель
                        copyBp.Number = originalBp.Number + "_copy";

                        // Сохраняем в БД
                        int id = PhoneCreate.Create(copyBp, "buttonphone");
                        ButtonPhoneCreate.Create(id);

                        // Копируем контакты (если нужно)
                        foreach (var contact in originalBp.Contacts)
                        {
                            var parts = contact.Split(new[] { ": " }, StringSplitOptions.None);
                            if (parts.Length == 2)
                            {
                                ButtonPhoneAddContact.AddContact(id, parts[0], parts[1]);
                                copyBp.Contacts.Add(contact);
                            }
                        }

                        Log($"Создана копия кнопочного телефона: {copyBp.Model}");
                        MessageBox.Show($"Кнопочный телефон скопирован!\nНовая модель: {copyBp.Model}\nНовый номер: {copyBp.Number}",
                            "Копирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadData();  // Обновляем таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите телефон для копирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearForm()
        {
            txtModel.Clear();
            txtNumber.Clear();
            txtBalance.Text = "0";
            txtSpecific.Text = "5000";
            cmbType.SelectedIndex = 0;
            dgvPhones.ClearSelection();
            lblStatus.Text = "Форма очищена";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string model = txtModel.Text;
                string number = txtNumber.Text;
                decimal balance = decimal.Parse(txtBalance.Text);

                if (string.IsNullOrEmpty(model) || string.IsNullOrEmpty(number))
                {
                    MessageBox.Show("Заполните модель и номер телефона!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbType.SelectedItem.ToString() == "Смартфон")
                {
                    double traffic = double.Parse(txtSpecific.Text);
                    Smartphone newPhone = new Smartphone(model, number, balance, traffic);
                    int id = PhoneCreate.Create(newPhone, "smartphone");
                    SmartphoneCreate.Create(id, newPhone);
                    Log($"Добавлен смартфон: {model} (ID: {id})");
                    MessageBox.Show($"Смартфон '{model}' добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    int maxContacts = int.Parse(txtSpecific.Text);
                    ButtonPhone newPhone = new ButtonPhone(model, number, balance, maxContacts);
                    int id = PhoneCreate.Create(newPhone, "buttonphone");
                    ButtonPhoneCreate.Create(id);
                    Log($"Добавлен кнопочный телефон: {model} (ID: {id})");
                    MessageBox.Show($"Кнопочный телефон '{model}' добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGetContacts_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is ButtonPhone bp)
            {
                // Получаем контакты из репозитория
                List<string> contacts = ButtonPhoneGetContacts.GetContacts(bp.Id);

                if (contacts.Count == 0)
                {
                    MessageBox.Show("Телефонная книга пуста!\nНет сохраненных контактов.",
                        "Контакты", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Log($"Просмотр контактов: {bp.Model} - контактов нет");
                }
                else
                {
                    // Формируем строку для вывода
                    string contactList = "КОНТАКТЫ:\n\n";
                    for (int i = 0; i < contacts.Count; i++)
                    {
                        contactList += $"{i + 1}. {contacts[i]}\n";
                    }
                    contactList += $"\nВсего контактов: {contacts.Count}/{bp.MaxContacts}";

                    MessageBox.Show(contactList, $"Контакты: {bp.Model}",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Log($"Просмотр контактов: {bp.Model} - {contacts.Count} контактов");

                    // Также выводим в лог
                    foreach (var contact in contacts)
                    {
                        Log($"  - {contact}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите кнопочный телефон!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBaseMethod_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Phone phone)
            {
                string result = phone.CheckBalance(); 
                Log(result);
                MessageBox.Show(result, "Баланс телефона", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите телефон!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Phone phone)
            {
                try
                {
                    phone.Model = txtModel.Text;
                    phone.Number = txtNumber.Text;
                    phone.Balance = decimal.Parse(txtBalance.Text);
                    PhoneUpdate.Update(phone);

                    if (phone is Smartphone sp)
                    {
                        sp.InternetTraffic = double.Parse(txtSpecific.Text);
                        SmartphoneUpdate.Update(sp);
                        Log($"✏ Обновлен смартфон: {sp.Model}");
                    }
                    //else if (phone is ButtonPhone bp)
                    //{
                    //    bp.MaxContacts = int.Parse(txtSpecific.Text);
                    //    ButtonPhoneUpdate.Update(bp);
                    //    Log($"✏ Обновлен кнопочный телефон: {bp.Model}");
                    //}

                    LoadData();
                    MessageBox.Show("Телефон обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите телефон для обновления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();  // перезагружает данные из БД
            Log("Список телефонов обновлен из базы данных");
            MessageBox.Show("Список телефонов обновлен!", "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Phone phone)
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить телефон '{phone.Model}'?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (phone is Smartphone)
                        SmartphoneDelete.Delete(phone.Id);
                    else if (phone is ButtonPhone)
                        ButtonPhoneDelete.Delete(phone.Id);

                    PhoneDelete.Delete(phone.Id);
                    Log($"Удален телефон: {phone.Model} (ID: {phone.Id})");
                    LoadData();
                    ClearForm();
                    MessageBox.Show("Телефон удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите телефон для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void BtnInstallApp_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Smartphone sp)
            {
                string appName = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите название приложения:\n\nДоступные приложения:\n" +
                    string.Join(", ", Smartphone.AvailableApps),
                    "Установка приложения",
                    "Telegram");

                if (!string.IsNullOrEmpty(appName))
                {
                    string result = sp.InstallApp(appName);
                    Log(result);

                    if (result.StartsWith("Успех"))
                    {
                        SmartphoneAddApp.AddApp(sp.Id, appName);
                        LoadData();
                    }

                    MessageBox.Show(result, "Результат", MessageBoxButtons.OK,
                        result.StartsWith("Успех") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnUseInternet_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Smartphone sp)
            {
                // Исправлено: правильно определяем тип контента
                string selectedItem = cmbContentType.SelectedItem.ToString();
                string contentType = "";

                if (selectedItem.Contains("текст"))
                    contentType = "текст";
                else if (selectedItem.Contains("аудио"))
                    contentType = "аудио";
                else if (selectedItem.Contains("видео"))
                    contentType = "видео";

                string mbInput = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Введите объем трафика в МБ:\n\nТип контента: {contentType}\nКоэффициент списания: {(contentType == "текст" ? "0.5" : contentType == "аудио" ? "1.5" : "3.0")}",
                    "Использование интернета",
                    "100");

                if (double.TryParse(mbInput, out double mb))
                {
                    string result = sp.UseInternet(contentType, mb);
                    Log(result);
                    SmartphoneUpdate.Update(sp);
                    LoadData();

                    MessageBox.Show(result, "Результат", MessageBoxButtons.OK,
                        result.StartsWith("Списано") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Введите корректное число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnTypeText_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is ButtonPhone bp)
            {
                string digits = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите цифры как на кнопочном телефоне:\n\n" +
                    "2=abc, 3=def, 4=ghi, 5=jkl, 6=mno,\n" +
                    "7=pqrs, 8=tuv, 9=wxyz, 0=пробел,\n" +
                    "*=стереть, #=завершить\n\n" +
                    "Пример: 4433555 555666: 'hello'",
                    "Набор текста",
                    "4433555 555666");

                string result = bp.TypeText(digits);
                Log(result);
                MessageBox.Show(result, "Результат набора текста", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSaveContact_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is ButtonPhone bp)
            {
                string name = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите имя контакта:",
                    "Сохранение контакта",
                    "Друг");

                string number = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите номер телефона:",
                    "Сохранение контакта",
                    "+79001234567");

                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(number))
                {
                    string result = bp.SaveContact(name, number);
                    Log(result);

                    if (result.StartsWith("Контакт"))
                    {
                        ButtonPhoneAddContact.AddContact(bp.Id, name, number);
                        LoadData();
                    }

                    MessageBox.Show(result, "Результат", MessageBoxButtons.OK,
                        result.StartsWith("Контакт") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnShowInfo_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Phone phone)
            {
                string info = phone.ShowInfo();
                Log(info);
                MessageBox.Show(info, $"Информация о {phone.Model}",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите телефон!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InitializeComponent()
        {
            // Пустой метод для совместимости
        }
    }
}