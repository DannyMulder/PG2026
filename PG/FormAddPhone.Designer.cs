namespace PG
{
    partial class FormAddPhone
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            BtnOk = new Button();
            TxtBrand = new TextBox();
            TxtModel = new TextBox();
            TxtSize = new TextBox();
            TxtPrice = new TextBox();
            BtnCancel = new Button();
            TxtStock = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(78, 35);
            label1.TabIndex = 0;
            label1.Text = "Merk";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Location = new Point(12, 45);
            label2.Name = "label2";
            label2.Size = new Size(78, 35);
            label2.TabIndex = 1;
            label2.Text = "Model";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Location = new Point(12, 80);
            label3.Name = "label3";
            label3.Size = new Size(78, 35);
            label3.TabIndex = 2;
            label3.Text = "Size";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Location = new Point(12, 115);
            label4.Name = "label4";
            label4.Size = new Size(78, 35);
            label4.TabIndex = 3;
            label4.Text = "Prijs";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnOk
            // 
            BtnOk.Location = new Point(53, 213);
            BtnOk.Name = "BtnOk";
            BtnOk.Size = new Size(113, 65);
            BtnOk.TabIndex = 6;
            BtnOk.Text = "Ok";
            BtnOk.UseVisualStyleBackColor = true;
            BtnOk.Click += BtnOk_Click;
            // 
            // TxtBrand
            // 
            TxtBrand.Location = new Point(122, 14);
            TxtBrand.Name = "TxtBrand";
            TxtBrand.PlaceholderText = "Required";
            TxtBrand.Size = new Size(289, 27);
            TxtBrand.TabIndex = 1;
            // 
            // TxtModel
            // 
            TxtModel.Location = new Point(122, 49);
            TxtModel.Name = "TxtModel";
            TxtModel.PlaceholderText = "Required";
            TxtModel.Size = new Size(289, 27);
            TxtModel.TabIndex = 2;
            // 
            // TxtSize
            // 
            TxtSize.Location = new Point(122, 88);
            TxtSize.Name = "TxtSize";
            TxtSize.Size = new Size(289, 27);
            TxtSize.TabIndex = 3;
            // 
            // TxtPrice
            // 
            TxtPrice.Location = new Point(122, 123);
            TxtPrice.Name = "TxtPrice";
            TxtPrice.Size = new Size(289, 27);
            TxtPrice.TabIndex = 4;
            // 
            // BtnCancel
            // 
            BtnCancel.Location = new Point(261, 213);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(113, 65);
            BtnCancel.TabIndex = 7;
            BtnCancel.Text = "Cancel";
            BtnCancel.UseVisualStyleBackColor = true;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // TxtStock
            // 
            TxtStock.Location = new Point(122, 158);
            TxtStock.Name = "TxtStock";
            TxtStock.Size = new Size(289, 27);
            TxtStock.TabIndex = 5;
            TxtStock.TextChanged += TxtStock_TextChanged;
            // 
            // label5
            // 
            label5.Location = new Point(12, 150);
            label5.Name = "label5";
            label5.Size = new Size(78, 35);
            label5.TabIndex = 11;
            label5.Text = "Voorraad";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormAddPhone
            // 
            ClientSize = new Size(423, 290);
            Controls.Add(TxtStock);
            Controls.Add(label5);
            Controls.Add(BtnCancel);
            Controls.Add(TxtPrice);
            Controls.Add(TxtSize);
            Controls.Add(TxtModel);
            Controls.Add(TxtBrand);
            Controls.Add(BtnOk);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormAddPhone";
            Load += FormAddPhone_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button BtnOk;
        private TextBox TxtBrand;
        private TextBox TxtModel;
        private TextBox TxtSize;
        private TextBox TxtPrice;
        private Button BtnCancel;
        private TextBox TxtStock;
        private Label label5;
    }
}