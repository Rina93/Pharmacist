using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pocket_pharmacist
{
    public partial class MainForm : Form
    {
        private List<Reminder> reminders = new List<Reminder>();

        public MainForm()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            string message = addMessageTextBox.Text;
            DateTime time = Convert.ToDateTime(addTimeTextBox.Text);

            addMessageTextBox.Text = "";
            addTimeTextBox.Text = "";

            if (time > DateTime.Now && !string.IsNullOrEmpty(message))
            {
                reminders.Add(new Reminder(message, time));
                listViewReminders.Items.Clear();
                foreach (var reminder in reminders)
                {
                    ListViewItem item = new ListViewItem($"{reminder.Message} ({ reminder.Time:dd.MM.yyyy HH:mm})");
                    item.SubItems.Add(reminder.Time.ToString("dd/MM/yyyy HH:mm"));
                    listViewReminders.Items.Add(item);
                }
            }
            else
            {
                MessageBox.Show("Неверный формат даты или пустое сообщение");
            }
        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            if (listViewReminders.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in listViewReminders.SelectedItems)
                {
                    reminders.Remove(reminders.Find(r => $"{r.Message} ({r.Time:dd.MM.yyyy HH:mm})" == item.Text));
                }
                listViewReminders.Items.Clear();
                foreach (var reminder in reminders)
                {
                    ListViewItem item = new ListViewItem($"{reminder.Message} ({reminder.Time:dd.MM.yyyy HH:mm})");
                    item.SubItems.Add(reminder.Time.ToString("dd/MM/yyyy HH:mm"));
                    listViewReminders.Items.Add(item);
                }
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            foreach (var reminder in reminders)
            {
                if (reminder.Time <= DateTime.Now)
                {
                    reminders.Remove(reminder);
                    listViewReminders.Items.Clear();
                    foreach (var remd in reminders)
                    {
                        ListViewItem item = new ListViewItem($"{reminder.Message} ({reminder.Time:dd.MM.yyyy HH:mm})");
                        item.SubItems.Add(remd.Time.ToString("dd/MM/yyyy HH:mm"));
                        listViewReminders.Items.Add(item);
                    }
                    MessageBox.Show(reminder.Message);
                    return;
                }
            }
        }

        public class Reminder
        {
            public string Message { get; set; }
            public DateTime Time { get; set; }

            public Reminder(string message, DateTime time)
            {
                Message = message;
                Time = time;
            }
        }
    }
}
