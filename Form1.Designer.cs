namespace WindowForm_P1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnDis = new Button();
            btnClick = new Button();
            SuspendLayout();
            // 
            // btnDis
            // 
            btnDis.DialogResult = DialogResult.OK;
            btnDis.Enabled = false;
            btnDis.Location = new Point(130, 48);
            btnDis.Name = "btnDis";
            btnDis.Size = new Size(112, 34);
            btnDis.TabIndex = 0;
            btnDis.Text = "Disabled";
            btnDis.UseVisualStyleBackColor = true;
            btnDis.Click += btnEn_Dis;
            // 
            // btnClick
            // 
            btnClick.Location = new Point(12, 48);
            btnClick.Name = "btnClick";
            btnClick.Size = new Size(112, 34);
            btnClick.TabIndex = 1;
            btnClick.Text = "Click it ";
            btnClick.UseVisualStyleBackColor = true;
            btnClick.Click += btnClick_Save;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClick);
            Controls.Add(btnDis);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnDis;
        private Button btnClick;
    }
}
