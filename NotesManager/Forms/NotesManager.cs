using NotesManager.Forms;

namespace NotesManager
{
    public partial class NoteManager : Form
    {
        public NoteManager()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            var noteInfo = new NoteInfo();
            noteInfo.ShowDialog();
            this.Close();
        }
    }
}
