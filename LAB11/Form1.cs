using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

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
            labelTitle.AutoSize = true;                                              //как по центру
            labelTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            labelTitle.Anchor = AnchorStyles.None;
            
            panelTop.Controls.Add(labelTitle);
            this.Controls.Add(panelTop);

            Panel panelBottom = new Panel();
            panelBottom.Height = 50;
            panelBottom.BackColor = Color.LightGray;
            panelBottom.Dock = DockStyle.Bottom;

            Label labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Dock = DockStyle.Fill;  
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;                        // Выравнивает текст ровно по центру

            panelBottom.Controls.Add(labelStatus);
            this.Controls.Add(panelBottom);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 100;                                               //дипсик load

            Label listTitle = new Label();
            listTitle.Text = "Список заметок";
            listTitle.Dock = DockStyle.Top;
            listTitle.Height = 40;

            ListBox list = new ListBox();
            list.Dock = DockStyle.Fill;

            list.Items.Add("Покупки");
            list.Items.Add("Учёба");
            list.Items.Add("Идеи");

            List<string> notes = new List<string>();

            notes.Add("");
            notes.Add(""); 
            notes.Add("");

            split.Panel1.Controls.Add(listTitle);               //от чегоо зависит порядок добавления
            split.Panel1.Controls.Add(list);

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
            textBox.Multiline = true;                               //чтобы было без
            textBox.Dock = DockStyle.Fill;

            group.Controls.Add(textBox);

            list.SelectedIndexChanged += (sender, e) =>                         //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
            {
                if (list.SelectedIndex >= 0)
                {
                    textBox.Text = notes[list.SelectedIndex];
                }
            };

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

            page1.Controls.Add(noteTitle);
            page1.Controls.Add(buttons);
            page1.Controls.Add(group);

            Label about = new Label();
            about.Text = "Приложение для создания заметок";
            about.Dock = DockStyle.Fill;
            about.TextAlign = ContentAlignment.MiddleLeft;                               //подробнее
            about.Font = new Font("Arial", 14, FontStyle.Regular);

            page2.Controls.Add(about);

            tabs.TabPages.Add(page1);
            tabs.TabPages.Add(page2);

            split.Panel2.Controls.Add(tabs);

            buttonSave.Click += (sender, e) =>
            {
                if (list.SelectedIndex >= 0)
                {
                  // Сохраняем текст
                    notes[list.SelectedIndex] = textBox.Text;

                    string selectedNoteName = list.SelectedItem?.ToString();
                    labelStatus.Text = $"Заметка «{selectedNoteName}» сохранена!";
                }
                else
                {
                    MessageBox.Show(
                        "Пожалуйста, выберите заметку из списка слева!", 
                        "Внимание", 
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            buttonClear.Click += (sender, e) =>
            {
                textBox.Clear();                                    
                labelStatus.Text = "Поле очищено";                  
            };

            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);
            this.Controls.Add(split);

        }
    }
}