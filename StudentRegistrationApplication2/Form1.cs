using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void DialogBoxx(string fName, string lName) 
        {
            MessageBox.Show("Student name: " + fName + " " + lName);
        }
        private void DialogBoxx(string fName, string lName, string program)
        {
            MessageBox.Show("Student name: " + fName + " " + lName + "\nProgram: " + program);
        }
        private void DialogBoxx(string fName, string lName, string program, string mName, string gender, string days, string months, string years)
        {
            MessageBox.Show(
               "Student name: " + fName + " " + mName + " " + lName + "\nGender: " + gender + "\nDate of Birth: "
               + days + "/" + months + "/" + years + "\nProgram: " + program);
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            for (int days = 1; days <= 31; days++)
            {
                day.Items.Add(days);
            }
            String[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            foreach (string m in months)
            {
                month.Items.Add(m);
            }

            for (int years = 1900; years <= 2026; years++)
            {
                year.Items.Add(years);
            }
            ArrayList Programs = new ArrayList();
            Programs.Add("Bachelor of Science in Computer Science");
            Programs.Add("Bachelor of Science in Information Technology");
            Programs.Add("Bachelor of Science in Information System");
            Programs.Add("Bachelor of Science in Computer Engineering");
            foreach (string program in Programs) { 
            programComboBox.Items.Add(program);
            }

        }

        private void register_Click(object sender, EventArgs e)
        {
            string lName = lastname.Text;
            string fName = firstname.Text;
            string mName = middlename.Text;

            string gender = "";

            if (rdb1.Checked) { gender = "Male"; }
            else if (rdb2.Checked) { gender = "Female"; }

            string days = day.SelectedItem.ToString();
            string months = month.SelectedItem.ToString();
            string years = year.SelectedItem.ToString();
            string program = programComboBox.SelectedItem.ToString();
           

            DialogBoxx(fName, lName);
            DialogBoxx(fName, lName, program);
            DialogBoxx(fName, lName, program, mName, gender, days, months, years);
        }
        private void button1_Click(object sender, EventArgs e)
        {
             OpenFileDialog OFD= new OpenFileDialog();
             OFD.Filter = "Image Files|*.jpg;*.jpeg;*.png;";

            if (OFD.ShowDialog() == DialogResult.OK)
            {
                studentImage.ImageLocation = OFD.FileName;
            }
        }
    }
}
