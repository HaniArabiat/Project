using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MyFirstWinForm
{

    public partial class fmrPizzaOrder : Form
    {
        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + CalulateTotalPrice().ToString();
        }

        float GetSelectedSizePrice()
        {
            if (rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }

            else if (rbMeduim.Checked)
            {
                return Convert.ToSingle(rbMeduim.Tag);
            }

            else if (rbLarge.Checked)
            {
                return Convert.ToSingle(rbLarge.Tag);
            }

            return 0;
        }

        float CalculateToppingPrice()
        {
            float ToppingsPrice = 0;

            if (chkExtraChees.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chkExtraChees.Tag);
            }

            if (chkMushrooms.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chkMushrooms.Tag);
            }


            if (chkTomatoes.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chkTomatoes.Tag);
            }


            if (chkOnion.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chkOnion.Tag);
            }

            if (chkOlives.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chkOlives.Tag);
            }


            if (chkGreenPepper.Checked)
            {
                ToppingsPrice += Convert.ToSingle(chkGreenPepper.Tag);
            }

            return ToppingsPrice;
        }

        float GetSelectedCrustPrice()
        {

            if (rbThen.Checked)
            {
                return Convert.ToSingle(rbThen.Tag);
            }

            else if (rbThick.Checked)
            {
                return Convert.ToSingle(rbThick.Tag);
            }


            return 0;
        }

        float CalulateTotalPrice()
        {
            return GetSelectedSizePrice() + CalculateToppingPrice() + GetSelectedCrustPrice();
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string sToppings = "";

            lblOrderedToppings.Text = "";

            if (chkExtraChees.Checked)
            {
                sToppings += "ExtraChees,";
            }

            if (chkMushrooms.Checked)
            {
                sToppings += "Mushrooms,";
            }


            if (chkTomatoes.Checked)
            {
                sToppings += "Tomatoes,";
            }


            if (chkOnion.Checked)
            {
                sToppings += "Onion,";
            }

            if (chkOlives.Checked)
            {
                sToppings += "Olives,";

            }


            if (chkGreenPepper.Checked)
            {
                sToppings += "GreenPepper,";
            }

           if(sToppings.StartsWith(","))
           { 
                sToppings=sToppings.Substring(1,sToppings.Length-1).Trim();
           }

           if(sToppings=="")
           {
                sToppings = "No Toppings";
           }

           lblOrderedToppings.Text = sToppings; 
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbMeduim.Checked)
            {
                lblSize.Text = "Meduim";
                return;
            }

            if (rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThen.Checked)
            {
                labOrderedWhereToEat.Text = "Then";
                return;
            }
            else if (rbThick.Checked)
            {
                labOrderedWhereToEat.Text = "Thick";
                return;
            }

        }

        void UpdateWhereToEat()
        {
            if (rbEatin.Checked)
            {
                lblWhereToEat.Text = "Eat in ";
            }

            else if(rbTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out ";
            }
        }

        void DisableForm()
        {
            ////// Groups
               gbSize.Enabled = false;        
               gbCrustType.Enabled = false;
               gbWhereToEat.Enabled = false;
               gbToppings.Enabled = false;
               btnOrderPizza.Enabled = false;


        }

        void Reset()
        {
            //////Reset Groups
            gbSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbWhereToEat.Enabled = true;
            gbToppings.Enabled = true;

            ///// Reset Size
            rbMeduim.Checked = true;

            ////Reset Toppings
            
            chkExtraChees.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkGreenPepper.Checked = false;
            chkTomatoes.Checked = false;
            
            ///Reset Crust Type
            
            rbThen.Checked = true;

            ///Reset Where To Eat 
            rbEatin.Checked = true;

            /// Reset Order Button
            btnOrderPizza.Enabled = true; 

        }

        void UpdateOrderSummery()
        {
            UpdateSize();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateToppings();
            UpdateTotalPrice();
        }

        public fmrPizzaOrder()
        {
            InitializeComponent();
        }

        ////////////Size
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMeduim_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateSize();
        }

        ////////////
        
        /////// Crust Type 
        private void rbThen_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        ////////////
       
        /////////// Where to Eat
        private void rbEatin_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        ////////////
        private void btnOrderPizza_Click_1(object sender, EventArgs e)
        {
           if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
           {
                MessageBox.Show( "Order Confirmed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DisableForm();
           }
        }

        ////////////Toppings
        
        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPepper_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        ////////// 
        
        private void btnResetFirm_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void fmrPizzaOrder_Load(object sender, EventArgs e)
        {
            UpdateOrderSummery();
        }
    }
}