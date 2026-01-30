namespace Client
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
            groupBox1 = new GroupBox();
            Btn_Disconnect = new Button();
            txt_Nick = new TextBox();
            label4 = new Label();
            btn_Connect = new Button();
            txt_ServerPort = new TextBox();
            txt_IpServer = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            chatBox = new RichTextBox();
            groupBox3 = new GroupBox();
            btn_SendMessage = new Button();
            txt_Message = new TextBox();
            label3 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(Btn_Disconnect);
            groupBox1.Controls.Add(txt_Nick);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btn_Connect);
            groupBox1.Controls.Add(txt_ServerPort);
            groupBox1.Controls.Add(txt_IpServer);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(13, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1372, 102);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Сервер";
            // 
            // Btn_Disconnect
            // 
            Btn_Disconnect.Enabled = false;
            Btn_Disconnect.Location = new Point(1174, 40);
            Btn_Disconnect.Name = "Btn_Disconnect";
            Btn_Disconnect.Size = new Size(192, 40);
            Btn_Disconnect.TabIndex = 7;
            Btn_Disconnect.Text = "Відключитись";
            Btn_Disconnect.UseVisualStyleBackColor = true;
            Btn_Disconnect.Click += Btn_Disconnect_Click;
            // 
            // txt_Nick
            // 
            txt_Nick.Location = new Point(631, 42);
            txt_Nick.Name = "txt_Nick";
            txt_Nick.Size = new Size(251, 39);
            txt_Nick.TabIndex = 6;
            txt_Nick.Text = "Vetal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(585, 46);
            label4.Name = "label4";
            label4.Size = new Size(49, 32);
            label4.TabIndex = 5;
            label4.Text = "Нік";
            // 
            // btn_Connect
            // 
            btn_Connect.Location = new Point(888, 39);
            btn_Connect.Name = "btn_Connect";
            btn_Connect.Size = new Size(192, 40);
            btn_Connect.TabIndex = 4;
            btn_Connect.Text = "Підключитись";
            btn_Connect.UseVisualStyleBackColor = true;
            btn_Connect.Click += btn_Connect_Click;
            // 
            // txt_ServerPort
            // 
            txt_ServerPort.Location = new Point(473, 39);
            txt_ServerPort.Name = "txt_ServerPort";
            txt_ServerPort.Size = new Size(106, 39);
            txt_ServerPort.TabIndex = 3;
            txt_ServerPort.Text = "8888";
            // 
            // txt_IpServer
            // 
            txt_IpServer.Location = new Point(110, 38);
            txt_IpServer.Name = "txt_IpServer";
            txt_IpServer.Size = new Size(282, 39);
            txt_IpServer.TabIndex = 2;
            txt_IpServer.Text = "127.0.0.1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(398, 45);
            label2.Name = "label2";
            label2.Size = new Size(69, 32);
            label2.TabIndex = 1;
            label2.Text = "Порт";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 45);
            label1.Name = "label1";
            label1.Size = new Size(96, 32);
            label1.TabIndex = 0;
            label1.Text = "Сервер";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(chatBox);
            groupBox2.Location = new Point(13, 205);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1372, 324);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Чат";
            // 
            // chatBox
            // 
            chatBox.Dock = DockStyle.Fill;
            chatBox.Location = new Point(3, 35);
            chatBox.Name = "chatBox";
            chatBox.Size = new Size(1366, 286);
            chatBox.TabIndex = 0;
            chatBox.Text = "";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(btn_SendMessage);
            groupBox3.Controls.Add(txt_Message);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(13, 535);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1372, 125);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Відправка повідомлень";
            // 
            // btn_SendMessage
            // 
            btn_SendMessage.Location = new Point(1105, 38);
            btn_SendMessage.Name = "btn_SendMessage";
            btn_SendMessage.Size = new Size(146, 81);
            btn_SendMessage.TabIndex = 3;
            btn_SendMessage.Text = "Відправити";
            btn_SendMessage.UseVisualStyleBackColor = true;
            btn_SendMessage.Click += btn_SendMessage_Click;
            // 
            // txt_Message
            // 
            txt_Message.Font = new Font("Segoe UI", 12F);
            txt_Message.Location = new Point(186, 38);
            txt_Message.Multiline = true;
            txt_Message.Name = "txt_Message";
            txt_Message.Size = new Size(902, 81);
            txt_Message.TabIndex = 2;
            txt_Message.KeyDown += txt_Message_KeyDown;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 38);
            label3.Name = "label3";
            label3.Size = new Size(174, 32);
            label3.TabIndex = 1;
            label3.Text = "Повідомлення";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1397, 672);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Чат";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox txt_IpServer;
        private Label label2;
        private Label label1;
        private Button btn_Connect;
        private TextBox txt_ServerPort;
        private RichTextBox chatBox;
        private Button btn_SendMessage;
        private TextBox txt_Message;
        private Label label3;
        private TextBox txt_Nick;
        private Label label4;
        private Button Btn_Disconnect;
    }
}
