using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Мои заметки";
            this.Size = new Size(700, 500);

            Panel panelTop = new Panel();
            panelTop.Height = 60;
            panelTop.BackColor = Color.LightBlue;
            panelTop.Dock = DockStyle.Top;

            Label labelTitle = new Label();
            labelTitle.Text = "МОИ ЗАМЕТКИ";
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            labelTitle.Anchor = AnchorStyles.None;

            panelTop.Controls.Add(labelTitle);

            labelTitle.Location = new Point((panelTop.Width - labelTitle.Width) / 2, 15);  //чтобы было по центру????????????????

            this.Controls.Add(panelTop);

            Panel panelBottom = new Panel();
            panelBottom.Height = 50;
            panelBottom.BackColor = Color.LightGray;
            panelBottom.Dock = DockStyle.Bottom;

            Label labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Location = new Point(10, 5);
            labelStatus.Name = "labelStatus";                       // Дадим имя, чтобы менять текст из кнопок????????????????????????
            panelBottom.Controls.Add(labelStatus);

            this.Controls.Add(panelBottom);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill; 
            split.SplitterDistance = 200;                            // Ширина левой панели????????????????????????????
            this.Controls.Add(split);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(10);                     // Отступы вокруг списка
            leftPanel.BackColor = Color.White;

            Label listTitle = new Label();
            listTitle.Text = "Список заметок";
            listTitle.Dock = DockStyle.Top;
            listTitle.Height = 40;

            ListBox list = new ListBox();
            list.Dock = DockStyle.Fill;

            list.Items.Add("Покупки");
            list.Items.Add("Учёба");
            list.Items.Add("Идеи");

            split.Panel1.Controls.Add(list);
            split.Panel1.Controls.Add(listTitle);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            TabPage page1 = new TabPage("Заметки");
            TabPage page2 = new TabPage("О программе");

            Label noteTitle = new Label();
            noteTitle.Text = "Текст заметки";
            noteTitle.Dock = DockStyle.Top;
            noteTitle.Height = 40;

            GroupBox group = new GroupBox();
            group.Dock = DockStyle.Fill;
            group.Text = "";

            TextBox textBox = new TextBox();
            textBox.Multiline = true;
            textBox.Dock = DockStyle.Fill;

            group.Controls.Add(textBox);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Bottom;
            buttons.Height = 50;

            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить";
            buttonSave.Size = new Size(100, 30);

            Button buttonClear = new Button();
            buttonClear.Text = "Очистить";
            buttonClear.Size = new Size(100, 30);

            buttons.Controls.Add(buttonSave);
            buttons.Controls.Add(buttonClear);

            page1.Controls.Add(group);
            page1.Controls.Add(buttons);
            page1.Controls.Add(noteTitle);

            Label about = new Label();
            about.Text = "Приложение для создания заметок";
            about.Dock = DockStyle.Fill;

            tabs.TabPages.Add(page1);
            tabs.TabPages.Add(page2);

            split.Panel2.Controls.Add(tabs);

            buttonSave.Click += (sender, e) =>
            {
                labelStatus.Text = "Заметка сохранена";
            };

            buttonClear.Click += (sender, e) =>
            {
                textBox.Clear();                                    // Очищаем текстовое поле
                labelStatus.Text = "Поле очищено";                  // Меняем текст внизу
            };

            this.Controls.Add(split);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);

        }
    }
}
