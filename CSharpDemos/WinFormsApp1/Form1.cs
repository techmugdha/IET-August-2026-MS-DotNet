namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Button btn = new Button();
            btn.Text = "Click Me";
            // Event += Delegate
            btn.Click += new EventHandler(My_Btn_Click);
            this.Controls.Add(btn);
        }
        private void My_Btn_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Hi there!");
        }
        
    }
}
