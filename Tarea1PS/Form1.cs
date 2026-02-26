using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;

namespace Tarea1PS
{
    public partial class Form1 : Form
    {
        string ruta = @"C:\CarpetaPrueba";

        
        string hashGuardado = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           string hash = CalcularHash("1234");
           hashGuardado = hash;
            
            BloquearCarpeta();
        }
        private string CalcularHash(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string hashIngresado = CalcularHash(textBox1.Text);

            if (hashIngresado == hashGuardado)
            {
                DesbloquearCarpeta();
                MessageBox.Show("Acceso concedido.");
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta.");
                textBox1.Clear();
            }
        }

        private void BloquearCarpeta()
        {
            if (!Directory.Exists(ruta))
            {
                MessageBox.Show("La carpeta no existe.");
                return;
            }

            DirectoryInfo dirInfo = new DirectoryInfo(ruta);
            DirectorySecurity dirSecurity = dirInfo.GetAccessControl();

            string usuario = Environment.UserName;

            FileSystemAccessRule regla = new FileSystemAccessRule(
            usuario,
            FileSystemRights.FullControl,
            AccessControlType.Deny);

            dirSecurity.AddAccessRule(regla);
            dirInfo.SetAccessControl(dirSecurity);
        }

        private void DesbloquearCarpeta()
        {
            DirectoryInfo dirInfo = new DirectoryInfo(ruta);
            DirectorySecurity dirSecurity = dirInfo.GetAccessControl();

            string usuario = Environment.UserName;

            FileSystemAccessRule regla = new FileSystemAccessRule(
            usuario,
            FileSystemRights.FullControl,
            AccessControlType.Deny);

            dirSecurity.RemoveAccessRule(regla);
            dirInfo.SetAccessControl(dirSecurity);
        }


        
        

        private void btnSalir_Click(object sender, EventArgs e)
        {
        Application.Exit();
        }
        
    }
}