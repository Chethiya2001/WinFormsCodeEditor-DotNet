using System.Windows.Forms.Integration;
using WinFormsCodeEditor;
using WpfControlLibrary;


namespace WinFormsCodeEditor
{
    public partial class MainFrom : Form
    {
        public MainFrom()
        {
            InitializeComponent();
            InitializeEditor();
        }

        private void InitializeEditor()
        {
            // create host
            var elementHost = new ElementHost
            {
                Dock = DockStyle.Fill
            };

            // create WPF UserControl (from your WpfControlLibrary)
            var editor = new UserControl1();

            // assign WPF control to host
            elementHost.Child = editor;

            // ADD the host to Panel2 (NOT to an event handler)
            splitContainer1.Panel2.Controls.Add(elementHost);

        }

        // keep event handlers,not use them as variables
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e) { }
    }
}
