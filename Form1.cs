using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        void SelectSize()
        {
            UpdatePrice();
            if (rbLarg.Checked)
            {
                labelSize.Text = "Larg";
            }else if (rbMedium.Checked)
            {
                labelSize.Text = "Medium";
            }else if (rbSmall.Checked) 
            {
                labelSize.Text = "Small";
            }
        }


        void SelectCust()
        {
            UpdatePrice();
            if (rbThin.Checked)
            {
                LCust.Text = "Thin Cust";
            }
            else if(rbThick.Checked)
            {
                LCust.Text = "Thick Cust";
            }
        }


        void SelectWhereEat()
        {
            if (rbEatIn.Checked)
            {
                LWhEat.Text = "Eat In";
            }else if (rbTackOut.Checked)
            {
                LWhEat.Text = "Tack Out";
            }
        }


        void SelectTopping()
        {
            UpdatePrice();
            string sTopping = "";
            if (cbExtraChees.Checked)
            {

                sTopping += "Extra Chees";
            }

            if (cbMushrooms.Checked)
            {
                sTopping += "/Mushrooms\n";
            }

            if (cbTomatoes.Checked)
            {
                sTopping += "/Tomatoes";
            }

      
            if (cbOnion.Checked)
            {
                sTopping += "/Onion\n";
            }


            if (cbOlives.Checked)
            {
                sTopping += "/Olives";
            }

            if (cbGreenPapers.Checked)
            {
                sTopping += "/GreenPapers";
            }

            if (sTopping.StartsWith("/"))
            {
                sTopping = sTopping.Substring(1, sTopping.Length - 1).Trim();
            }

            if (sTopping == "")
                sTopping = "No Toppings";

            labelTopping.Text = sTopping;
        }


        float CalculateSize()
        {
            
            if (rbLarg.Checked)
            {
                return Convert.ToSingle(rbLarg.Tag);
            }else if (rbMedium.Checked)
            {
                return Convert.ToSingle(rbMedium.Tag);
            }
            else
            {
                return Convert.ToSingle(rbSmall.Tag);
            }
        }


        float CalculateTopping()
        {
            float TotalToppingPrice = 0;
            if (cbExtraChees.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(cbExtraChees.Tag);
            }
             if(cbMushrooms.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(cbMushrooms.Tag);
            }
             if (cbTomatoes.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(cbTomatoes.Tag);
            }
             if (cbOnion.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(cbOnion.Tag);
            }
             if (cbOlives.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(cbOlives.Tag);

            }
            if(cbGreenPapers.Checked)
            {
                TotalToppingPrice += Convert.ToSingle(cbGreenPapers.Tag);
            }
            return TotalToppingPrice;
        }


        float CalculateCrust()
        {
            if (rbThin.Checked)
            {
                return Convert.ToSingle(rbThin.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThick.Tag);
            }
        }

        float CalculateTotalePrice()
        {
             return CalculateSize() + CalculateTopping() + CalculateCrust();
        }

        void UpdatePrice()
        {
            LabelPrice.Text = CalculateTotalePrice().ToString() + "$";
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            SelectSize();
            
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            SelectSize();
           
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {

            SelectSize();
           
        }


        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            SelectCust();
          
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            SelectCust();
        
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            SelectWhereEat();
        }

        private void rbTackOut_CheckedChanged(object sender, EventArgs e)
        {
            SelectWhereEat();
        }

        private void cbExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            SelectTopping();
          
        }

        private void cbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            SelectTopping();
            
        }

        private void cbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            SelectTopping();
            
        }

        private void cbOnion_CheckedChanged(object sender, EventArgs e)
        {
            SelectTopping();
          
        }

        private void cbOlives_CheckedChanged(object sender, EventArgs e)
        {
            SelectTopping();
            
        }

        private void cbGreenPapers_CheckedChanged(object sender, EventArgs e)
        {
            SelectTopping();
            
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure Ordered ?", "Confirm", MessageBoxButtons.OKCancel
                , MessageBoxIcon.Question
                , MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("process is successfully!", "successfully"
                    , MessageBoxButtons.OK, MessageBoxIcon.Information);


                gbSize.Enabled = false;
                gbTopping.Enabled = false;
                gbWhereEat.Enabled = false;
                gbOrderSummary.Enabled = false;
                gbCrust.Enabled = false;
                btnOrderPizza.Enabled = false;  
            }
            
            
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure Reset ?", "Confirm", MessageBoxButtons.OKCancel
               , MessageBoxIcon.Question
               , MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("process is successfully!", "Success"
                    , MessageBoxButtons.OK, MessageBoxIcon.Information);


                gbSize.Enabled = true;
                gbTopping.Enabled = true;
                gbWhereEat.Enabled = true;
                gbOrderSummary.Enabled = true;
                gbCrust.Enabled = true;
                btnOrderPizza.Enabled = true;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            float Total = CalculateTotalePrice();
            Total = (float)numericUpDown1.Value * Total;
            LabelPrice.Text = Total.ToString() + "$";
        }
    }
}

