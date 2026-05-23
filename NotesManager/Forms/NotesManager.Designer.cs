namespace NotesManager
{
    partial class NoteManager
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
            DataGridOfNotes = new DataGridView();
            AddButton = new Button();
            EditButton = new Button();
            DeleteButton = new Button();
            DeleteAllCompletedButton = new Button();
            ReloadListButton = new Button();
            NotesName = new DataGridViewTextBoxColumn();
            DateTimeReminder = new DataGridViewTextBoxColumn();
            Priority = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ComboBoxOfPriority = new ComboBox();
            LabelOfPriority = new Label();
            ((System.ComponentModel.ISupportInitialize)DataGridOfNotes).BeginInit();
            SuspendLayout();
            // 
            // DataGridOfNotes
            // 
            DataGridOfNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridOfNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridOfNotes.Columns.AddRange(new DataGridViewColumn[] { NotesName, DateTimeReminder, Priority, Status });
            DataGridOfNotes.Location = new Point(12, 12);
            DataGridOfNotes.Name = "DataGridOfNotes";
            DataGridOfNotes.RowHeadersVisible = false;
            DataGridOfNotes.RowHeadersWidth = 62;
            DataGridOfNotes.Size = new Size(820, 485);
            DataGridOfNotes.TabIndex = 0;
            // 
            // AddButton
            // 
            AddButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            AddButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            AddButton.Location = new Point(12, 590);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(258, 52);
            AddButton.TabIndex = 1;
            AddButton.Text = "Добавить";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // EditButton
            // 
            EditButton.Anchor = AnchorStyles.Bottom;
            EditButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            EditButton.Location = new Point(301, 590);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(258, 52);
            EditButton.TabIndex = 2;
            EditButton.Text = "Редактировать";
            EditButton.UseVisualStyleBackColor = true;
            // 
            // DeleteButton
            // 
            DeleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DeleteButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            DeleteButton.Location = new Point(574, 590);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(258, 52);
            DeleteButton.TabIndex = 3;
            DeleteButton.Text = "Удалить";
            DeleteButton.UseVisualStyleBackColor = true;
            // 
            // DeleteAllCompletedButton
            // 
            DeleteAllCompletedButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            DeleteAllCompletedButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            DeleteAllCompletedButton.Location = new Point(53, 668);
            DeleteAllCompletedButton.Name = "DeleteAllCompletedButton";
            DeleteAllCompletedButton.Size = new Size(337, 50);
            DeleteAllCompletedButton.TabIndex = 4;
            DeleteAllCompletedButton.Text = "Удалить все выполненные";
            DeleteAllCompletedButton.UseVisualStyleBackColor = true;
            // 
            // ReloadListButton
            // 
            ReloadListButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ReloadListButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ReloadListButton.Location = new Point(422, 668);
            ReloadListButton.Name = "ReloadListButton";
            ReloadListButton.Size = new Size(337, 50);
            ReloadListButton.TabIndex = 5;
            ReloadListButton.Text = "Обновить список";
            ReloadListButton.UseVisualStyleBackColor = true;
            // 
            // NotesName
            // 
            NotesName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            NotesName.HeaderText = "Название";
            NotesName.MinimumWidth = 8;
            NotesName.Name = "NotesName";
            // 
            // DateTimeReminder
            // 
            DateTimeReminder.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DateTimeReminder.HeaderText = "Дата и время напоминания";
            DateTimeReminder.MinimumWidth = 8;
            DateTimeReminder.Name = "DateTimeReminder";
            // 
            // Priority
            // 
            Priority.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Priority.HeaderText = "Приоритет";
            Priority.MinimumWidth = 8;
            Priority.Name = "Priority";
            // 
            // Status
            // 
            Status.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Status.HeaderText = "Статус";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            // 
            // ComboBoxOfPriority
            // 
            ComboBoxOfPriority.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ComboBoxOfPriority.FormattingEnabled = true;
            ComboBoxOfPriority.Items.AddRange(new object[] { "Все", "Высокий", "Средний", "Низкий" });
            ComboBoxOfPriority.Location = new Point(254, 520);
            ComboBoxOfPriority.Name = "ComboBoxOfPriority";
            ComboBoxOfPriority.Size = new Size(547, 33);
            ComboBoxOfPriority.TabIndex = 6;
            // 
            // LabelOfPriority
            // 
            LabelOfPriority.Anchor = AnchorStyles.Left;
            LabelOfPriority.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LabelOfPriority.Location = new Point(35, 512);
            LabelOfPriority.Name = "LabelOfPriority";
            LabelOfPriority.Size = new Size(166, 43);
            LabelOfPriority.TabIndex = 7;
            LabelOfPriority.Text = "Приоритет";
            // 
            // NoteManager
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(844, 730);
            Controls.Add(LabelOfPriority);
            Controls.Add(ComboBoxOfPriority);
            Controls.Add(ReloadListButton);
            Controls.Add(DeleteAllCompletedButton);
            Controls.Add(DeleteButton);
            Controls.Add(EditButton);
            Controls.Add(AddButton);
            Controls.Add(DataGridOfNotes);
            MinimumSize = new Size(866, 786);
            Name = "NoteManager";
            Text = "Менеджер заметок";
            ((System.ComponentModel.ISupportInitialize)DataGridOfNotes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DataGridOfNotes;
        private Button AddButton;
        private Button EditButton;
        private Button DeleteButton;
        private Button DeleteAllCompletedButton;
        private Button ReloadListButton;
        private DataGridViewTextBoxColumn NotesName;
        private DataGridViewTextBoxColumn DateTimeReminder;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn Status;
        private ComboBox ComboBoxOfPriority;
        private Label LabelOfPriority;
    }
}
