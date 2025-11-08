namespace ProyectCalc
{
    public partial class Form1 : Form
    {
        double valor1 = 0, valor2 = 0;
        string operacion = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_0_Click(object sender, EventArgs e)
        {
            txt_resultado.Text += ((Button)sender).Text;
        }

        private void btn_division_Click(object sender, EventArgs e)
        {
            valor1 = double.Parse(txt_resultado.Text);
            operacion = "/";
            txt_resultado.Clear();
        }

        private void btn_igual_Click(object sender, EventArgs e)
        {
            valor2 = double.Parse(txt_resultado.Text);

            switch (operacion)
            {
                case "+": txt_resultado.Text = (valor1 + valor2).ToString(); break;
                case "-": txt_resultado.Text = (valor1 - valor2).ToString(); break;
                case "*": txt_resultado.Text = (valor1 * valor2).ToString(); break;
                case "/":
                    if (valor2 != 0)
                        txt_resultado.Text = (valor1 / valor2).ToString();
                    else
                        MessageBox.Show("No se puede dividir entre 0");
                    break;
            }

        }

        private void btn_multiplicacion_Click(object sender, EventArgs e)
        {
            valor1 = double.Parse(txt_resultado.Text);
            operacion = "*";
            txt_resultado.Clear();
        }

        private void btn_resta_Click(object sender, EventArgs e)
        {
            valor1 = double.Parse(txt_resultado.Text);
            operacion = "-";
            txt_resultado.Clear();
        }

        private void btn_suma_Click(object sender, EventArgs e)
        {
            valor1 = double.Parse(txt_resultado.Text);
            operacion = "+";
            txt_resultado.Clear();
        }

        private void btn_neg_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_resultado.Text))
            {
                double valor = double.Parse(txt_resultado.Text);
                txt_resultado.Text = (-valor).ToString();
            }
        }

        private void txt_resultado_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            txt_resultado.Clear();
            valor1 = 0;
            valor2 = 0;
            operacion = "";
        }
    }
}
