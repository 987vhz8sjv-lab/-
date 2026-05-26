using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Магическая_пекарня.Properties;

namespace Магическая_пекарня
{
    public partial class Form1 : Form
    {
        int coins = 100;
        int num4 = 5;
        int num5 = 5;
        int num6 = 5;
        int num7 = 5;
        int num8 = 5;
        int num9 = 5;
        int num10 = 5;
        int num11 = 5;
       
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int checkedCount = 0;
            if (checkBox1.Checked) checkedCount++;
            if (checkBox2.Checked) checkedCount++;
            if (checkBox3.Checked) checkedCount++;
            if (checkBox4.Checked) checkedCount++;
            if (checkBox5.Checked) checkedCount++;
            if (checkBox6.Checked) checkedCount++;
            if (checkBox7.Checked) checkedCount++;
            if (checkBox8.Checked) checkedCount++;
            if (radioButton1.Checked) 
            {
                if (checkBox1.Checked && checkBox2.Checked && checkedCount==2 )
                {
                    
                    label1.Text = "Результат: Лунный свет окутал печь.. \n Вы приготовили Лунный кекс ";
                    pictureBox3.Image = Resources.лунное_печенье;
                     coins += 10;
                    num4 -= 1;
                    num5 -= 1;
                    label4.Text = num4 + "штук";
                   
                    label5.Text = num5 + "штук";

                    label2.Text = "Монеты:" + coins;
                    
                }
                else
                {
                    label1.Text = "Результат: Ингредиенты не подошли друг другу...\nПолучилось странное тесто.";
                    pictureBox3.Image = Resources.странное_тесто;
                    num4 -= 1;
                    num5 -= 1;
                    label4.Text = num4 + "штук";

                    label5.Text = num5 + "штук";
                    if (coins >= 10)
                    {
                        coins -= 10;
                        label2.Text = "Монеты:" + coins;
                        
                    }
                    else
                    {
                        label2.Text = "Недостаточно монет";
                    }
                }
            }
            if (radioButton2.Checked) 
            {
                if (checkBox1.Checked && checkBox3.Checked && checkBox8.Checked && checkedCount ==3)
                {
                    label1.Text = "Результат: Пламя вспыхнуло внутри духовки!\nОгненный пирог готов!";
                    pictureBox3.Image = Resources.огненный_пирог;
                    coins += 10;
                    num4 -= 1;
                    num6 -= 1;
                    num11 -= 1;
                    label4.Text = num4 + "штук";

                    label6.Text = num6 + "штук";
                    label11.Text = num11 + "штук";
                    label2.Text = "Монеты:" + coins;
                }
                else 
                {
                    label1.Text = "Результат: Из печи пошёл чёрный дым!\nВыпечка сгорела.";
                    pictureBox3.Image = Resources.сгоревшая_выпечка;
                    num4 -= 1;
                    num6 -= 1;
                    num11 -= 1;
                    label4.Text = num4 + "штук";

                    label6.Text = num6 + "штук";
                    label11.Text = num11 + "штук";
                    if (coins >= 10)
                    {
                        coins -= 10;

                        label2.Text = "Монеты:" + coins;
                    }
                    else
                    {
                        label2.Text = "Недостаточно монет";
                    }
                }
            }
            if (radioButton3.Checked)
            {
                if (checkBox1.Checked && checkBox5.Checked && checkedCount ==2)
                {
                    label1.Text = "Результат: Холодный пар поднялся над тестом...\nВы создали Морозное печенье!";
                    pictureBox3.Image = Resources.Морозное_печенье;
                    coins += 10;
                    num4 -= 1;
                    num8 -= 1;
                    
                    label4.Text = num4 + "штук";

                    label8.Text = num8 + "штук";
                   
                    label2.Text = "Монеты:" + coins;
                }
                else
                {
                    label1.Text = "Результат: Магия вышла из-под контроля!\nРецепт провалился.";
                    pictureBox3.Image = Resources.странное_тесто;
                    num4 -= 1;
                    num8 -= 1;

                    label4.Text = num4 + "штук";

                    label8.Text = num8 + "штук";
                    if (coins >= 10)
                    {
                        coins -= 10;
                        label2.Text = "Монеты:" + coins;
                    }
                    else
                    {
                        label2.Text = "Недостаточно монет";
                    }
                }
            }
            if (radioButton4.Checked)
            {
                if (checkBox1.Checked && checkBox4.Checked && checkBox6.Checked && checkedCount ==3)
                {
                    label1.Text = "Результат: Золотые искры закружились в воздухе!\nПирожное феникса получилось идеально!";
                    pictureBox3.Image = Resources.Пирожное_феникса;
                    coins += 10;
                    num4 -= 1;
                    num7 -= 1;
                    num9 -= 1;
                    label4.Text = num4 + "штук";
                    label7.Text = num7 + "штук";
                    label9.Text = num9 + "штук";
                    label2.Text = "Монеты:" + coins;

                }
                else
                {
                    label1.Text = "Результат: Из печи пошёл чёрный дым!\nВыпечка сгорела.";
                    pictureBox3.Image = Resources.сгоревшая_выпечка;
                    num4 -= 1;
                    num7 -= 1;
                    num9 -= 1;
                    label4.Text = num4 + "штук";
                    label7.Text = num7 + "штук";
                    label9.Text = num9 + "штук";
                    if (coins >= 10)
                    {
                        coins -= 10;
                        label2.Text = "Монеты:" + coins;
                    }
                    else
                    {
                        label2.Text = "Недостаточно монет";
                    }
                }
            }
            if (radioButton5.Checked)
            {
                if (checkBox1.Checked && checkBox7.Checked && checkedCount ==2)
                {
                    label1.Text = "Результат: Тень промелькнула внутри печи...\nТёмный тарт успешно приготовлен.";
                    pictureBox3.Image = Resources.Темный_тарт;
                    coins += 10;
                    num4 -= 1;
                    num10 -= 1;
                   
                    label4.Text = num4 + "штук";
                    label10.Text = num10 + "штук";
                   
                    label2.Text = "Монеты:" + coins;
                }
                else
                {
                    label1.Text = "Результат: Печь издала странный звук...\nКажется, десерт был проклят.";
                    pictureBox3.Image = Resources.проклятый_десерт;
                    if (coins >= 10)
                    {
                        coins -= 10;
                        label2.Text = "Монеты:" + coins;
                    }
                    else
                    {
                        label2.Text = "Недостаточно монет";
                    }
                }
            }

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
            checkBox8.Checked = false;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            label1.Text = "Результат:";
            pictureBox3.Image = null;

}

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (checkBox16.Checked && coins >= 10)
            {
                coins -= 10;
                label2.Text = "Монеты:" + coins;
                num4 += 1;
                label4.Text = num4 + "штук";
            }
            if (checkBox15.Checked && coins >= 15)
            {
                coins -= 15;
                label2.Text = "Монеты:" + coins;
                num5 += 1;
                label5.Text = num5 + "штук";
            }
            if (checkBox14.Checked && coins >= 25)
            {
                coins -= 25;
                label2.Text = "Монеты:" + coins;
                num6 += 1;
                label6.Text = num6 + "штук";
            }
            if (checkBox13.Checked && coins >= 20)
            {
                coins -= 20;
                label2.Text = "Монеты:" + coins;
                num7 += 1;
                label7.Text = num7+ "штук";
            }
            if (checkBox12.Checked && coins>=40)
            {
                coins -= 40;
                label2.Text = "Монеты:" + coins;
                num8 += 1;
                label8.Text = num8 + "штук";
            }
            if (checkBox11.Checked && coins >= 30)
            {
                coins -= 30;
                label2.Text = "Монеты:" + coins;
                num9 += 1;
                label9.Text = num9 + "штук";
            }
            if (checkBox10.Checked && coins >= 50)
            {
                coins -= 50;
                label2.Text = "Монеты:" + coins;
                num10 += 1;
                label10.Text = num10 + "штук";
            }
            if (checkBox9.Checked && coins >= 25)
            {
                coins -= 25;
                label2.Text = "Монеты:" + coins;
                num11 += 1;
                label11.Text = num11 + "штук";
            }
        }

        private void checkBox17_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}