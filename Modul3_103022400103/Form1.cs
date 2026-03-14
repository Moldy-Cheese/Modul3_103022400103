namespace Modul3_103022400103
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cbAkhir_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {
            
            
            double celcius = 0;
            double nAkhir = 0;

            if (cbAwal.SelectedItem == null || cbAkhir.SelectedItem == null)
            {
                MessageBox.Show("Pilih satuan terlebih dahulu!");
            }
            else
            {
                string suhu1 = Convert.ToString(cbAwal.SelectedItem);
                string suhu2 = Convert.ToString(cbAkhir.SelectedItem);
                if (nilAwal.Text == "" || nilAwal.Text == null)
                {
                    MessageBox.Show("Masukkan angka yang valid!");
                }else
                {
                    int input = Convert.ToInt32(nilAwal.Text);
                    double nAwal = Convert.ToDouble(input);
                    if (suhu1 == "Celcius")
                    {
                        celcius = nAwal;
                    }
                    else if (suhu1 == "Kelvin")
                    {
                        celcius = nAwal - 273.15; 
                    }
                    else if (suhu1 == "Fahrenheit")
                    {
                        celcius = (nAwal - 32) * 5 / 9;
                    }
                    else if (suhu1 == "Reamur")
                    {
                        celcius = nAwal * 5 / 4;
                    }

                    if (suhu2 == "Celcius")
                    {
                        nAkhir = celcius;
                    }
                    else if (suhu2 == "Kelvin")
                    {
                        nAkhir = nAwal + 273.15;
                    }
                    else if (suhu2 == "Fahrenheit")
                    {
                        nAkhir = (nAwal * 9 / 5) + 32;
                    }
                    else if (suhu2 == "Reamur")
                    {
                        nAkhir = nAwal * 4 / 5;
                    }

                    nilAkhir.Text = nAkhir.ToString();
                }

                
            }
           

        }
    }
}
