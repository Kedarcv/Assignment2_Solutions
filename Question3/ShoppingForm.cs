using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Question3 {
    class Item {
        public string Name {get;set;}=""
        public decimal Price {get;set;}
        public override string ToString() => $"{Name}: {Price:C}";
    }
    public class ShoppingForm : Form {
        List<Item> cart = new List<Item>();
        TextBox txtItem, txtPrice;
        ListBox list;
        ComboBox cbMembership;
        Label lblFinal;
        public ShoppingForm() {
            Text = "Shopping Cart"; Size = new System.Drawing.Size(400, 400);
            Controls.Add(new Label { Text="Item:", Left=10, Top=10 });
            Controls.Add(txtItem = new TextBox { Left=80, Top=10 });
            Controls.Add(new Label { Text="Price:", Left=10, Top=40 });
            Controls.Add(txtPrice = new TextBox { Left=80, Top=40 });
            var btnAdd = new Button { Text="Add", Left=10, Top=70 };
            btnAdd.Click += (s, e) => AddItem();
            Controls.Add(btnAdd);
            Controls.Add(list = new ListBox{ Left=10, Top=100, Width=360, Height=100 });
            Controls.Add(new Label { Text="Membership:", Left=10, Top=210 });
            Controls.Add(cbMembership = new ComboBox { Left=100, Top=210, DropDownStyle=ComboBoxStyle.DropDownList });
            cbMembership.Items.AddRange(new[]{"Regular", "Silver", "Gold", "Platinum"});
            cbMembership.SelectedIndex = 0;
            var btnCalc = new Button { Text="Calculate", Left=10, Top=240, Width=100 };
            btnCalc.Click += (s, e) => Calc();
            Controls.Add(btnCalc);
            Controls.Add(lblFinal = new Label { Top=280, Left=10, Width=360, Height=80 });
        }
        void AddItem() {
            try {
                if(string.IsNullOrWhiteSpace(txtItem.Text)) throw new Exception("Enter item name");
                if(!decimal.TryParse(txtPrice.Text, out decimal price) || price<0) throw new Exception("Invalid price");
                cart.Add(new Item{ Name=txtItem.Text, Price=price });
                list.Items.Add(cart.Last());
            } catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
        void Calc() {
            decimal sub = cart.Sum(c => c.Price);
            decimal discount = 0;
            var mem = cbMembership.SelectedItem.ToString();
            if(mem == "Silver" && sub > 100) discount = sub * 0.05m;
            if(mem == "Gold" && sub > 200) discount = sub * 0.10m;
            if(mem == "Platinum" && sub > 300) discount = sub * 0.15m;
            decimal t1 = sub - discount;
            decimal extra = t1 > 500 ? t1 * 0.10m : 0;
            decimal final = t1 - extra;
            lblFinal.Text = $"Subtotal: {sub:C}\nMembership Discount: {discount:C}\nExtra Discount(>500): {extra:C}\nFinal Total: {final:C}";
        }
    }
}