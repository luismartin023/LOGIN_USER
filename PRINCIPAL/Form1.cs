namespace PRINCIPAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = textUsername.Text;
            string password = textPassword.Text;

            if (IsValidUser(username, password))
            {
                MessageBox.Show("BIENVENIDO AL SISTEMA");
            }
            else
            {
                MessageBox.Show("ERROR, INTRODUCE LOS DATOS DE NUEVO");
            }
        }
        private bool IsValidUser(string username, string password)
        {
            if (username == "LuisMartinPM" && password == "Luis2233")
            {
                return true;
            }
            return false;
        }
    }
}
