using System.Configuration;
using System.Windows.Forms;
using System.Xml.Linq;
using Core;
using Ninject;
using Shared;




namespace WinFormsApp
{

    public partial class MainForm : Form, IJerboaView
    {
            public event Action<int> JerboaSelected;
            public event Action AddJerboa;
            public event Action<int> RemoveJerboa;
            public event Action<int> PetJerboa;
            public event Action<int> FeedJerboa;
            public event Action RefreshJerboaRe;
            public event Action<int> JerboaDiagramRequested; // Добавлено для диаграммы
            
            // Локальные данные
            private List<JerboaColor> _availableColors;
            private Dictionary<int, Jerboa> _jerboasCache = new Dictionary<int, Jerboa>();

        public MainForm()
        {
            InitializeComponent();
            SetupEventHandlers();


        }
        public int GetSelectedJerboaId()
        {
            if (listViewJerboas.SelectedItems.Count > 0)
            {
                var selectedItem = listViewJerboas.SelectedItems[0];
                return (int)selectedItem.Tag;
            }
            return 0;
        }
       
        private void SetupEventHandlers()
        {
            // Кнопка "Добавить"
            btnAdd.Click += (sender, e) =>
            {
                AddJerboa?.Invoke();
                RefreshJerboaRe?.Invoke();
            };

            // Кнопка "Удалить"
            btnRemove.Click += (sender, e) =>
            {
                int id = GetSelectedJerboaId();
                if (id > 0)
                {
                    RemoveJerboa?.Invoke(id);
                    RefreshJerboaRe?.Invoke();
                }
            };

            // Кнопка "Погладить"
            btnPet.Click += (sender, e) =>
            {
                int id = GetSelectedJerboaId();
                if (id > 0)
                {
                    PetJerboa?.Invoke(id);
                    RefreshJerboaRe?.Invoke();
                }
            };

            // Кнопка "Покормить"
            btnFeed.Click += (sender, e) =>
            {
                int id = GetSelectedJerboaId();
                if (id > 0)
                {
                    FeedJerboa?.Invoke(id);
                    RefreshJerboaRe?.Invoke();
                }
            };

            

            // Кнопка "Диаграмма"
            btnDiagram.Click += (sender, e) =>
            {
                int id = GetSelectedJerboaId();
                if (id > 0)
                {
                    JerboaDiagramRequested?.Invoke(id);
                }
            };

            // Кнопка "Выйти"
            btnExit.Click += (sender, e) =>
            {
                Application.Exit();
                
            };

            // Выбор в ListView
            listViewJerboas.SelectedIndexChanged += (sender, e) =>
            {
                int id = GetSelectedJerboaId();
                if (id > 0)
                {
                    JerboaSelected?.Invoke(id);
                    //UpdateSelectionLabel(id);
                }
            };

            // Двойной клик по ListView (погладить)
            listViewJerboas.DoubleClick += (sender, e) =>
            {
                int id = GetSelectedJerboaId();
                if (id > 0)
                {
                    PetJerboa?.Invoke(id);
                    RefreshJerboaRe?.Invoke();
                }
            };
        }

        public void DisplayJerboas(List<Jerboa> jerboas)
        {
            Invoke((MethodInvoker)delegate
            {
                try
                {
                    listViewJerboas.Items.Clear();
                    _jerboasCache.Clear();

                    foreach (var jerboa in jerboas)
                    {
                        var item = new ListViewItem(jerboa.Id.ToString());
                        item.SubItems.Add(jerboa.Name);
                        item.SubItems.Add(jerboa.Color?.Name ?? "Неизвестно");
                        item.SubItems.Add(jerboa.countOfTouches.ToString());
                        item.SubItems.Add(jerboa.countOfFeedings.ToString());
                        item.Tag = jerboa.Id;

                        listViewJerboas.Items.Add(item);
                        _jerboasCache[jerboa.Id] = jerboa;
                    }

                    // Обновить статистику
                    //UpdateStats(jerboas);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка отображения списка: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
        }

        
        public void DisplayMessage(string message)
        {
            Invoke((MethodInvoker)delegate
            {
                MessageBox.Show(message, "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        

        public (string name, int colorId) GetNewJerboaData()
        {
            try
            {
                // Создаем форму добавления и передаем доступные цвета
                using (var addForm = new addForm(_availableColors))
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        // Возвращаем данные из формы
                        return (addForm.JerboaName, addForm.SelectedColorId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при вводе данных: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Если пользователь отменил или произошла ошибка
            return (null, 0);
        }

        // МЕТОД ДЛЯ УСТАНОВКИ СПИСКА ЦВЕТОВ (должен быть вызван из Presenter)
        public void SetAvailableColors(List<JerboaColor> colors)
        {
            _availableColors = colors ?? new List<JerboaColor>();
        }

        public void ShowDiagram(int jerboaId)
        {
            if (_jerboasCache.TryGetValue(jerboaId, out var jerboa))
            {
                using (var diagramForm = new DiagramForm(jerboa))
                {
                    diagramForm.ShowDialog();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        

        private void InitializeComponent()
        {


            label1 = new Label();
            btnAdd = new Button();
            btnDiagram = new Button();
            btnRemove = new Button();
            btnPet = new Button();
            btnFeed = new Button();
            btnExit = new Button();
            listViewJerboas = new ListView();
            ID = new ColumnHeader();
            Имя = new ColumnHeader();
            Цвет = new ColumnHeader();
            Поглаживаний = new ColumnHeader();
            Кормлений = new ColumnHeader();
            button1 = new Button();

            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(614, 32);
            label1.TabIndex = 0;
            label1.Text = "=== ПУСТЫНЯ С ТУШКАНЧИКАМИ ДОСТУПНА ===";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(528, 59);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(107, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            //btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(528, 179);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(107, 34);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Удалить";
            btnRemove.UseVisualStyleBackColor = true;
            //btnRemove.Click += btnRemove_Click;
            // 
            // btnPet
            // 
            btnPet.Location = new Point(528, 99);
            btnPet.Name = "btnPet";
            btnPet.Size = new Size(107, 34);
            btnPet.TabIndex = 4;
            btnPet.Text = "Погладить";
            btnPet.UseVisualStyleBackColor = true;
            
            // 
            // btnFeed
            // 
            btnFeed.Location = new Point(528, 139);
            btnFeed.Name = "btnFeed";
            btnFeed.Size = new Size(107, 34);
            btnFeed.TabIndex = 5;
            btnFeed.Text = "Покормить";
            btnFeed.UseVisualStyleBackColor = true;
            
            // 
            // btnExit
            // 
            btnExit.Location = new Point(528, 368);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(107, 34);
            btnExit.TabIndex = 6;
            btnExit.Text = "выйти";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // listViewJerboas
            // 
            listViewJerboas.Columns.AddRange(new ColumnHeader[] { ID, Имя, Цвет, Поглаживаний, Кормлений });
            listViewJerboas.FullRowSelect = true;
            listViewJerboas.GridLines = true;
            listViewJerboas.Location = new Point(12, 59);
            listViewJerboas.MultiSelect = false;
            listViewJerboas.Name = "listViewJerboas";
            listViewJerboas.Size = new Size(510, 343);
            listViewJerboas.TabIndex = 7;
            listViewJerboas.UseCompatibleStateImageBehavior = false;
            listViewJerboas.View = View.Details;
            listViewJerboas.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // ID
            // 
            ID.Text = "ID";
            ID.Width = 50;
            // 
            // Имя
            // 
            Имя.Text = "Имя";
            Имя.Width = 100;
            // 
            // Цвет
            // 
            Цвет.Text = "Цвет";
            Цвет.Width = 100;
            // 
            // Поглаживаний
            // 
            Поглаживаний.Text = "Поглаживаний";
            Поглаживаний.Width = 100;
            // 
            // Кормлений
            // 
            Кормлений.Text = "Кормлений";
            Кормлений.Width = 100;

            // 
            // MainForm
            // 
            ClientSize = new Size(647, 427);
            Controls.Add(button1);
            Controls.Add(listViewJerboas);
            Controls.Add(btnExit);
            Controls.Add(btnFeed);
            Controls.Add(btnPet);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Name = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();

            // ... существующий код ...

            btnDiagram = new Button();
            
            btnDiagram.Location = new Point(528, 219);
            btnDiagram.Name = "btnDiagram";
            btnDiagram.Size = new Size(107, 34);
            btnDiagram.TabIndex = 8;
            btnDiagram.Text = "Диаграмма";
            btnDiagram.UseVisualStyleBackColor = true;
            //btnDiagram.Click += btnDiagram_Click;

            // ... в Controls.Add добавьте:
            Controls.Add(btnDiagram);


            
        }


        private Label label1;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnPet;
        private Button btnFeed;
        private Button btnExit;
        private Button btnDiagram;


        private ListView listViewJerboas;

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private ColumnHeader ID;
        private ColumnHeader Имя;
        private ColumnHeader Цвет;
        private ColumnHeader Поглаживаний;
        private ColumnHeader Кормлений;

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        private Button button1;
    }
}
