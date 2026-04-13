using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaDesktopApp
{
    public partial class frmOrderPage : Form
    {
        public frmOrderPage()
        {
            InitializeComponent();
           
        }
        void UpdateToppings()
        {
            string toppings = "";
            if (cbChees.Checked)
            {
                toppings += " Chees ,";
            }
            if (cbGpepar.Checked)
            {
                toppings += "Green pepar,";
            }
            if (cbMash.Checked)
            {
                toppings += " Mashroom ,";
            }
            if (cbOnion.Checked)
            {
                toppings += " Onion ,";
            }
            if (cbTomatoes.Checked)
            {
                toppings += " Tomatoes ,";
            }
            if (cbOlives.Checked)
            {
                toppings += " Olives ,";
            }
           if (toppings =="")
            {
                toppings = "No Toppings";
            }
            tbToppings.Text = toppings;
        }
        void UpdateSize()
        {
            if (rbLarge.Checked)
            {
                tbSize.Text = "Large";
            }
            else if (rbSmall.Checked)
            {
                tbSize.Text = "Small";
            }
            else { tbSize.Text = "Miduim"; }
        }
        void UpdateCrusty()
        {
            if (rdThinCrust.Checked)
            {
                tbCrustType.Text = "Thin Crust";

            }
            else
            {
                tbCrustType.Text = "Thik Crust";

            }
        }
        
        short GetCrustPrice()
        {
            string tag;
            if(rdThinCrust.Checked)
            {
                 tag=rdThinCrust.Tag.ToString();
                return short.Parse(tag);
            }
            else
            {
                tag = rdThinkCrust.Tag.ToString();
                return short.Parse(tag);
            }
                
        }
        short GetSizePrice()
        {
            string tag;
            if (rbSmall.Checked)
            {
                tag=rbSmall.Tag.ToString();
                return short.Parse(tag);
            }
            else
            {
                tag = rbLarge.Tag.ToString();
                return short.Parse(tag);
            }
        }
        short GetToppingsPrice()
        {
            short tag=0;
            if(cbChees.Checked)
            {
                tag+= short.Parse(cbChees.Tag.ToString());
            }
            if (cbGpepar.Checked)
            {
                tag += short.Parse(cbGpepar.Tag.ToString());
            }
            if (cbMash.Checked)
            {
                tag += short.Parse(cbMash.Tag.ToString());
            }
            if (cbOlives.Checked)
            {
                tag += short.Parse(cbOlives.Tag.ToString());

            }
            if (cbTomatoes.Checked)
            {
                tag +=short.Parse(cbTomatoes.Tag.ToString());
            }
            return tag;
        }

        void CalculateTotalPrice()
        {

            lblPrice.Text = Convert.ToString(GetCrustPrice() + GetSizePrice()+ GetToppingsPrice());
        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            CalculateTotalPrice();


        }

        private void rbMid_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            CalculateTotalPrice();


        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            CalculateTotalPrice();
        }

        private void cbChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            CalculateTotalPrice();
        }
        private void cbMash_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            CalculateTotalPrice();
        }

        private void cbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            CalculateTotalPrice();
        }

        private void cbGpepar_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            CalculateTotalPrice();
        }

        private void cbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            CalculateTotalPrice();
        }

        private void rdThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrusty();
            CalculateTotalPrice();
        }

        private void rdThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrusty();
            CalculateTotalPrice();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEatIn.Checked) { 
                tbWhereToEat.Text= rbEatIn.Text;
            }
            CalculateTotalPrice();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTakeOut.Checked) {
                tbWhereToEat.Text = rbTakeOut.Text;

            }
            CalculateTotalPrice();
        }
        void DefaultValue()
        {
            rbSmall.Checked = true;
            cbChees.Checked = false;
            cbGpepar.Checked = false;
            cbOlives.Checked = false;
            cbOnion.Checked = false;
            cbTomatoes.Checked = true;
            cbMash.Checked = false;
            UpdateToppings();
            UpdateSize();
            UpdateCrusty();

        }
        void DisableForm()
        {

            gbCrusty.Enabled = false;
            SizeGroup.Enabled = false;
            gbEat.Enabled = false;
            gbToppings.Enabled = false;
            

        }
        private void btnOrder_Click(object sender, EventArgs e)
        {
                if (MessageBox.Show("send your order ", "confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                ==DialogResult.OK) {
                MessageBox.Show("your order is sent succufully ", "order state",MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisableForm();
                 }

        }
       

        private void ResetForm()
        {
            gbToppings.Enabled = true;
            gbCrusty.Enabled = true;
            gbEat.Enabled = true;
            SizeGroup.Enabled = true;
            rbSmall.Enabled = true;
            rbTakeOut.Enabled = true;
            rdThinCrust.Enabled = true;
            DefaultValue();

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void gbCrusty_Enter(object sender, EventArgs e)
        {

        }
    }
}
