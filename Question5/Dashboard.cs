using System;
using System.Windows.Forms;
namespace Question5 {
    public class LoginForm : Form {
        TextBox txtUser, txtPass;
        public LoginForm() {
            Text="Login"; Size=new System.Drawing.Size(300, 200);
            Controls.Add(new Label{Text="User: admin, Pass: admin", Top=10, Left=10, Width=200});
            Controls.Add(new Label{Text="Username:", Top=40, Left=10});
            Controls.Add(txtUser = new TextBox{Top=40, Left=100});
            Controls.Add(new Label{Text="Password:", Top=70, Left=10});
            Controls.Add(txtPass = new TextBox{Top=70, Left=100, PasswordChar='*'});
            var btn = new Button{Text="Login", Top=100, Left=100};
            btn.Click += (s,e) => {
                if(txtUser.Text=="admin" && txtPass.Text=="admin") {
                    this.Hide(); new DashboardForm().ShowDialog(); this.Close();
                } else MessageBox.Show("Invalid credentials");
            };
            Controls.Add(btn);
        }
    }
    public class DashboardForm : Form {
        public DashboardForm() {
            Text="Dashboard"; Size=new System.Drawing.Size(300, 250);
            var b1 = new Button{Text="Student Mgmt", Top=20, Left=50, Width=150};
            b1.Click += (s,e) => new DummyForm("Student Registration").ShowDialog();
            var b2 = new Button{Text="Banking Ops", Top=70, Left=50, Width=150};
            b2.Click += (s,e) => new DummyForm("Banking Operations").ShowDialog();
            var b3 = new Button{Text="Shopping Calc", Top=120, Left=50, Width=150};
            b3.Click += (s,e) => new DummyForm("Shopping Calculator").ShowDialog();
            Controls.Add(b1); Controls.Add(b2); Controls.Add(b3);
        }
    }
    public class DummyForm : Form {
        public DummyForm(string name) {
            Text = name; Size = new System.Drawing.Size(300, 300);
            Controls.Add(new Label{Text=$"Welcome to {name} page!", Top=50, Left=50, Width=200});
        }
    }
}