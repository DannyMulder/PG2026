namespace PG
{
    partial class Main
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
            listPhones = new ListBox();
            btnAddPhone = new Button();
            btnModify = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // listPhones
            // 
            listPhones.FormattingEnabled = true;
            listPhones.Location = new Point(12, 12);
            listPhones.Name = "listPhones";
            listPhones.Size = new Size(532, 424);
            listPhones.TabIndex = 0;
            listPhones.SelectedIndexChanged += ListPhones_SelectedIndexChanged;
            // 
            // btnAddPhone
            // 
            btnAddPhone.Location = new Point(553, 12);
            btnAddPhone.Name = "btnAddPhone";
            btnAddPhone.Size = new Size(138, 64);
            btnAddPhone.TabIndex = 1;
            btnAddPhone.Text = "+";
            btnAddPhone.UseVisualStyleBackColor = true;
            btnAddPhone.Click += BtnAddPhone_Click;
            // 
            // btnModify
            // 
            btnModify.Location = new Point(553, 82);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(138, 64);
            btnModify.TabIndex = 2;
            btnModify.Text = "Aanpassen";
            btnModify.UseVisualStyleBackColor = true;
            btnModify.Click += BtnModify_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(553, 152);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 64);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Verwijderen";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnModify);
            Controls.Add(btnAddPhone);
            Controls.Add(listPhones);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listPhones;
        private Button btnAddPhone;
        private Button btnModify;
        private Button btnDelete;
    }
}
