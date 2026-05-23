namespace NotesManager.Forms
{
    partial class NoteInfo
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
            LabelOfNotesName = new Label();
            this.TextBoxNoteName = new TextBox();
            TextBoxPriority = new TextBox();
            LabelOfPriority = new Label();
            CheckBoxOfReady = new CheckBox();
            LabelOfReady = new Label();
            SuspendLayout();
            // 
            // LabelOfNotesName
            // 
            LabelOfNotesName.AutoSize = true;
            LabelOfNotesName.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LabelOfNotesName.Location = new Point(12, 26);
            LabelOfNotesName.Name = "LabelOfNotesName";
            LabelOfNotesName.Size = new Size(249, 38);
            LabelOfNotesName.TabIndex = 0;
            LabelOfNotesName.Text = "Название заметки";
            // 
            // TextBoxNoteName
            // 
            this.TextBoxNoteName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.TextBoxNoteName.Location = new Point(12, 76);
            this.TextBoxNoteName.Name = "TextBoxNoteName";
            this.TextBoxNoteName.Size = new Size(836, 31);
            this.TextBoxNoteName.TabIndex = 1;
            // 
            // TextBoxPriority
            // 
            TextBoxPriority.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TextBoxPriority.Location = new Point(12, 186);
            TextBoxPriority.Name = "TextBoxPriority";
            TextBoxPriority.Size = new Size(836, 31);
            TextBoxPriority.TabIndex = 2;
            // 
            // LabelOfPriority
            // 
            LabelOfPriority.AutoSize = true;
            LabelOfPriority.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LabelOfPriority.Location = new Point(12, 127);
            LabelOfPriority.Name = "LabelOfPriority";
            LabelOfPriority.Size = new Size(154, 38);
            LabelOfPriority.TabIndex = 3;
            LabelOfPriority.Text = "Приоритет";
            // 
            // CheckBoxOfReady
            // 
            CheckBoxOfReady.AutoSize = true;
            CheckBoxOfReady.Location = new Point(12, 295);
            CheckBoxOfReady.Name = "CheckBoxOfReady";
            CheckBoxOfReady.Size = new Size(121, 29);
            CheckBoxOfReady.TabIndex = 4;
            CheckBoxOfReady.Text = "checkBox1";
            CheckBoxOfReady.UseVisualStyleBackColor = true;
            // 
            // LabelOfReady
            // 
            LabelOfReady.AutoSize = true;
            LabelOfReady.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LabelOfReady.Location = new Point(12, 237);
            LabelOfReady.Name = "LabelOfReady";
            LabelOfReady.Size = new Size(217, 38);
            LabelOfReady.TabIndex = 5;
            LabelOfReady.Text = "Выполненность";
            // 
            // NoteInfo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(870, 559);
            Controls.Add(LabelOfReady);
            Controls.Add(CheckBoxOfReady);
            Controls.Add(LabelOfPriority);
            Controls.Add(TextBoxPriority);
            Controls.Add(this.TextBoxNoteName);
            Controls.Add(LabelOfNotesName);
            Name = "NoteInfo";
            Text = "Информация о заметке";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelOfNotesName;
        private TextBox textBox1;
        private TextBox TextBoxPriority;
        private Label LabelOfPriority;
        private CheckBox CheckBoxOfReady;
        private Label LabelOfReady;
    }
}