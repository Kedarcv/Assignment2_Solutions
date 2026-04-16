using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Question1 {
    public class MainForm : Form {
        private List<Student> students = new List<Student>();
        private TextBox txtName, txtID, txtAge, txtProgram, txtSearch;
        private ListBox list;
        private Label lblCount;
        public MainForm() {
            Text = "Student Management System"; Size = new System.Drawing.Size(400, 450);
            Controls.Add(new Label { Text = "ID:", Left=10, Top=10 });
            Controls.Add(txtID = new TextBox { Left=80, Top=10 });
            Controls.Add(new Label { Text = "Name:", Left=10, Top=40 });
            Controls.Add(txtName = new TextBox { Left=80, Top=40 });
            Controls.Add(new Label { Text = "Age:", Left=10, Top=70 });
            Controls.Add(txtAge = new TextBox { Left=80, Top=70 });
            Controls.Add(new Label { Text = "Program:", Left=10, Top=100 });
            Controls.Add(txtProgram = new TextBox { Left=80, Top=100 });
            var btnAdd = new Button { Text="Add", Left=10, Top=130 };
            btnAdd.Click += (s, e) => Add();
            Controls.Add(btnAdd);
            Controls.Add(new Label { Text="Search:", Left=200, Top=10 });
            Controls.Add(txtSearch = new TextBox { Left=200, Top=40 });
            var btnSearch = new Button { Text="Search", Left=200, Top=70 };
            btnSearch.Click += (s, e) => Search();
            Controls.Add(btnSearch);
            list = new ListBox { Left=10, Top=170, Width=360, Height=150 };
            Controls.Add(list);
            Controls.Add(lblCount = new Label { Text="Total: 0", Left=10, Top=330 });
            var btnDel = new Button { Text="Delete", Left=100, Top=330 };
            btnDel.Click += (s, e) => Delete();
            Controls.Add(btnDel);
        }
        void Add() {
            try {
                if(string.IsNullOrWhiteSpace(txtName.Text)) throw new Exception("Name empty");
                if(string.IsNullOrWhiteSpace(txtID.Text)) throw new Exception("ID empty");
                if(!int.TryParse(txtAge.Text, out int age)) throw new Exception("Invalid Age");
                students.Add(new Student { ID=txtID.Text, Name=txtName.Text, Age=age, Program=txtProgram.Text });
                UpdateUI();
            } catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
        void Search() {
            var q = txtSearch.Text.ToLower();
            var res = students.Where(x => x.Name.ToLower().Contains(q) || x.ID.ToLower().Contains(q)).ToArray();
            list.Items.Clear(); list.Items.AddRange(res);
        }
        void Delete() {
            if(list.SelectedItem is Student s) { students.Remove(s); UpdateUI(); }
        }
        void UpdateUI() {
            list.Items.Clear(); list.Items.AddRange(students.ToArray());
            lblCount.Text = $"Total: {students.Count}";
        }
    }
}