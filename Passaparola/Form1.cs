using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Passaparola
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
        int soruno = 0, dogru = 0, yanlis = 0;
        

        private void richTextBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                switch (soruno)
                {
                    case 1:
                        if (richTextBox1.Text == "Akdeniz")
                        {
                            button1.BackColor = Color.Green;
                            dogru++;
                            label2.Text=dogru.ToString();
                        }
                        else
                        {
                            button1.BackColor = Color.Red;
                            yanlis++;
                            label4.Text=dogru.ToString();
                        }
                        break;

                    case 2:
                        if (richTextBox1.Text == "bursa")
                        {
                            button2.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                        else
                        {
                            button2.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                        break;

                    case 3:
                        if (richTextBox1.Text == "Cuma")
                        {
                            button3.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                        else
                        {
                            button3.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                        break;


                    case 4:
                        if (richTextBox1.Text == "diyarbakır")
                        {
                            button4.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                        else
                        {
                            button4.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                        break;

                    case 5:
                        if (richTextBox1.Text == "eski")
                        {
                            button5.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                        else
                        {
                            button5.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                        break;



                    case 6:
                        if (richTextBox1.Text == "ferman")
                        {
                            button6.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                        else
                        {
                            button6.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                        break;
                


                 case 7:
                    if (richTextBox1.Text == "güneş")
                    {
                        button7.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                    else
                    {
                        button7.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                    break;
                



                 case 8:
                    if (richTextBox1.Text == "ferman")
                    {
                        button8.BackColor = Color.Green;
                            dogru++;
                            label2.Text = dogru.ToString();
                        }
                    else
                    {
                        button8.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = dogru.ToString();
                        }
                    break;

                } } }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel2.Text = "Başla";
            soruno++;
            this.Text = soruno.ToString();
            if (soruno == 1)
            {
                richTextBox1.Text = "Ülkemizin güney kısmındaki kıyı bölgesi";
                button1.BackColor = Color.Yellow;

            }
            if (soruno == 2)
            {
                richTextBox1.Text = "Müslümanların Kutsal günü?";
                button2.BackColor = Color.Yellow;
            }

                if (soruno == 3)
                {
                    richTextBox1.Text = "Müslümanların Kutsal günü?";
                    button3.BackColor = Color.Yellow;
                }

                if (soruno == 4)
                {
                    richTextBox1.Text = "Yeni kelimesinin zıt anlamalısı?";
                    button4.BackColor = Color.Yellow;
                }


                if (soruno == 5)
                {
                    richTextBox1.Text = "Karpuzuyla ünlü ilimiz?";
                    button5.BackColor = Color.Yellow;
                }
                if (soruno == 6)
                {
                    richTextBox1.Text = "Padişahın emirlerinin yazılı hali";
                    button6.BackColor = Color.Yellow;
                }
                if (soruno == 7)
                {
                    richTextBox1.Text = "Dünyanın ısı kaynağı";
                    button7.BackColor = Color.Yellow;
                }
                if (soruno == 8)
                {
                    richTextBox1.Text = "Öğrencilerin kötü arne getirince bakıştığı nesne?";
                    button8.BackColor = Color.Yellow;
                }
                if (soruno == 9)
                {
                    richTextBox1.Text = "gülüyle ünlü ilimiz?";
                    button9.BackColor = Color.Yellow;
                }
                if (soruno == 10)
                {
                    richTextBox1.Text = "Mersinin diğer ismi?";
                    button10.BackColor = Color.Yellow;
                }
                if (soruno == 11)
                {
                    richTextBox1.Text = "Askeri bir topluluk";
                    button11.BackColor = Color.Yellow;
                }
                if (soruno == 12)
                {
                    richTextBox1.Text = "Malatya'nın meşhur meyvesi";
                    button12.BackColor = Color.Yellow;
                }
                if (soruno == 13)
                {
                    richTextBox1.Text = "Her yıl bahar aylarında düzenlenen meşhur çiçek festivali";
                    button13.BackColor = Color.Yellow;
                }
                if (soruno == 14)
                {
                    richTextBox1.Text = "Yılın 3. ayı";
                    button14.BackColor = Color.Yellow;
                }
                if (soruno == 15)
                {
                    richTextBox1.Text = "Üflemeli bir müzik aleti ";
                    button15.BackColor = Color.Yellow;
                }

                if (soruno == 16)
                {
                    richTextBox1.Text = "Halk şairi?";
                    button16.BackColor = Color.Yellow;
                }
                if (soruno == 17)
                {
                    richTextBox1.Text = "Çoçukların en sevdiği sebzeli yemek";
                    button17.BackColor = Color.Yellow;
                }
                if (soruno == 18)
                {
                    richTextBox1.Text = "11 ayın sultanı";
                    button18.BackColor = Color.Yellow;
                }
                if (soruno == 19)
                {
                    richTextBox1.Text = "ingilizcede yılan";
                    button19.BackColor = Color.Yellow;
                }

                if (soruno == 20)
                {
                    richTextBox1.Text = "Ümit kelimesinin eş anlamlısı";
                    button20.BackColor = Color.Yellow;
                }
                if (soruno == 21)
                {
                    richTextBox1.Text = "Türkiyenin megastarı";
                    button21.BackColor = Color.Yellow;
                }
                if (soruno == 22)
                {
                    richTextBox1.Text = "Kahvaltısı ile ünlü ilimiz";
                    button22.BackColor = Color.Yellow;
                }
                if (soruno == 23)
                {
                    richTextBox1.Text = "Şimşek kelimesinin eş anlamlısı";
                    button23.BackColor = Color.Yellow;
                }
                if (soruno == 24)
                {
                    richTextBox1.Text = "Ege Bölgesinin en çok ağaçı bulunan yağıda yapılan bir kahvaltı besinş";
                    button24.BackColor = Color.Yellow;
                }
            }
        }
    }

