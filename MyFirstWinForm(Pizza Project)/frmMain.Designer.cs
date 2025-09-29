namespace MyFirstWinForm
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnShowFrm1 = new System.Windows.Forms.Button();
            this.btnShowFormAsDialog = new System.Windows.Forms.Button();
            this.btnMessageBoxForm = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnShowFrm1
            // 
            this.btnShowFrm1.Location = new System.Drawing.Point(302, 65);
            this.btnShowFrm1.Name = "btnShowFrm1";
            this.btnShowFrm1.Size = new System.Drawing.Size(177, 67);
            this.btnShowFrm1.TabIndex = 3;
            this.btnShowFrm1.Text = "Show Part 1";
            this.btnShowFrm1.UseVisualStyleBackColor = true;
            this.btnShowFrm1.Click += new System.EventHandler(this.btnShowFrm1_Click);
            // 
            // btnShowFormAsDialog
            // 
            this.btnShowFormAsDialog.Location = new System.Drawing.Point(302, 160);
            this.btnShowFormAsDialog.Name = "btnShowFormAsDialog";
            this.btnShowFormAsDialog.Size = new System.Drawing.Size(177, 67);
            this.btnShowFormAsDialog.TabIndex = 4;
            this.btnShowFormAsDialog.Text = "Show Form As Dialog";
            this.btnShowFormAsDialog.UseVisualStyleBackColor = true;
            this.btnShowFormAsDialog.Click += new System.EventHandler(this.btnShowFormAsDialog_Click);
            // 
            // btnMessageBoxForm
            // 
            this.btnMessageBoxForm.Location = new System.Drawing.Point(302, 255);
            this.btnMessageBoxForm.Name = "btnMessageBoxForm";
            this.btnMessageBoxForm.Size = new System.Drawing.Size(177, 67);
            this.btnMessageBoxForm.TabIndex = 5;
            this.btnMessageBoxForm.Text = "Show Message Box";
            this.btnMessageBoxForm.UseVisualStyleBackColor = true;
            this.btnMessageBoxForm.Click += new System.EventHandler(this.btnMessageBoxForm_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(302, 350);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(171, 60);
            this.button2.TabIndex = 7;
            this.button2.Text = "CheckBox/Radio/Group";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnMessageBoxForm);
            this.Controls.Add(this.btnShowFormAsDialog);
            this.Controls.Add(this.btnShowFrm1);
            this.Name = "frmMain";
            this.Text = "Main Form";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnShowFrm1;
        private System.Windows.Forms.Button btnShowFormAsDialog;
        private System.Windows.Forms.Button btnMessageBoxForm;
        private System.Windows.Forms.Button button2;
    }
}