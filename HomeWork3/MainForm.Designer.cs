namespace HomeWork3
{
    partial class MainForm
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
            txtMessage = new TextBox();
            cmbChannel = new ComboBox();
            btnSend = new Button();
            listLog = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 50);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(714, 23);
            txtMessage.TabIndex = 0;
            // 
            // cmbChannel
            // 
            cmbChannel.FormattingEnabled = true;
            cmbChannel.Items.AddRange(new object[] { "Email", "SMS", "Push" });
            cmbChannel.Location = new Point(12, 129);
            cmbChannel.Name = "cmbChannel";
            cmbChannel.Size = new Size(225, 23);
            cmbChannel.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnSend.Location = new Point(12, 178);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(142, 54);
            btnSend.TabIndex = 2;
            btnSend.Text = "Отправить уведомление";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // listLog
            // 
            listLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listLog.FormattingEnabled = true;
            listLog.ItemHeight = 15;
            listLog.Location = new Point(12, 238);
            listLog.Name = "listLog";
            listLog.Size = new Size(710, 379);
            listLog.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(94, 21);
            label1.TabIndex = 4;
            label1.Text = "Сообщение";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(12, 105);
            label2.Name = "label2";
            label2.Size = new Size(63, 21);
            label2.TabIndex = 5;
            label2.Text = "Каналы";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(386, 9);
            label3.Name = "label3";
            label3.Size = new Size(344, 15);
            label3.TabIndex = 6;
            label3.Text = "Пасхалка: Введите МОМО (только не пугайтесь пожалуйста )";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(739, 648);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listLog);
            Controls.Add(btnSend);
            Controls.Add(cmbChannel);
            Controls.Add(txtMessage);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сервис уведомлений";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMessage;
        private ComboBox cmbChannel;
        private Button btnSend;
        private ListBox listLog;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
