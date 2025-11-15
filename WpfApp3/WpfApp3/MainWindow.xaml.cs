using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        private void cci_Click(object sender, RoutedEventArgs e)
        {
            string chislo = (string)((Button)e.OriginalSource).Content; //Нужно для того, чтобы число вводилось и превращалось из текста в число.
            text.Text = text.Text + chislo;
            chislo = "";
        }
        double apl = 0;
        double ami = 0;
        double ade = 0;
        double aum = 0;
        double per = 0;
        double re;
        int zapis = 0;
        int posleravno = 1;
        int udal = -1;
        string znak = "";
        string historiya;

        void zapisfun() //Проверка для записи в историю
        {
            if (zapis == 1)
            {
                if (posleravno == 1)
                {
                    historiya += per;
                    posleravno = 0;
                }
            }
        }
        void rez()//Считает ответ
        {
            if (double.TryParse(text.Text, out double vt)) //Проверяет двойное нажатие, чтобы не ломалось
            {
                if (apl != 0)//Проверяет что ты делаешь, т.е. умножаешь, делишь и т.п.
                {
                    zapisfun();
                    if (zapis == 1)//Нужно если ты складываешь
                    {
                        znak += '+';
                        historiya += znak;
                        znak = "";
                        historiya += vt;
                    }
                    re = per + vt;
                    text.Text = re.ToString();
                    per = re;
                    apl = 0;
                }
                else if (ami != 0)
                {
                    zapisfun();
                    if (zapis == 1)//Нужно если ты вычитаешь
                    {
                        znak += '-';
                        historiya += znak;
                        znak = "";
                        historiya += vt;
                    }
                    re = per - vt;
                    text.Text = re.ToString();
                    per = re;
                    ami = 0;
                }
                else if (aum != 0)
                {
                    zapisfun();
                    if (zapis == 1)//Нужно если ты умножаешь
                    {
                        znak += '*';
                        historiya += znak;
                        znak = "";
                        historiya += vt;
                    }
                    re = per * vt;
                    text.Text = re.ToString();
                    per = re;
                    aum = 0;
                }
                else if (ade != 0)
                {
                    if (vt != 0)
                    {
                        zapisfun();
                        if (zapis == 1)//Нужно если ты делишь
                        {
                            znak += '/';
                            historiya += znak;
                            znak = "";
                            historiya += vt;
                        }
                        re = per / vt;
                        text.Text = re.ToString();
                        per = re;
                        ade = 0;
                    }
                    else
                    {
                        MessageBox.Show("Извините, на ноль делить нельзя");//На ноль реально не делится
                        zapisfun();
                        if (zapis == 1)
                        {
                            znak += '/';
                            historiya += znak;
                            znak = "";
                            historiya += vt;
                        }
                        re = per / vt;
                        ade = 0;
                        per = 0;
                    }
                }
            }

        }
        private void ac_Click(object sender, RoutedEventArgs e)//Обнуление всего
        {
            text.Text = "";
            apl = 0;
            ami = 0;
            ade = 0;
            aum = 0;
            per = 0;
            if (zapis == 1)
            {
                historiya = "";
            }

        }
        private void pl_Click(object sender, RoutedEventArgs e)//Добавляет + в уравнение
        {
            if (per == 0)
            {
                if (double.TryParse(text.Text, out double vt))//Проверяет двойное нажатие, чтобы не ломалось
                {
                    per = double.Parse(text.Text);
                    text.Text = "";
                }

            }
            else
            {
                rez();
                text.Text = "";
            }
            apl = 1;
            ami = 0;
            ade = 0;
            aum = 0;
        }

        private void mi_Click(object sender, RoutedEventArgs e)//Добавляет минус в уравнение
        {
            if (per == 0)
            {
                if (double.TryParse(text.Text, out double vt))//Проверяет двойное нажатие, чтобы не ломалось
                {
                    per = double.Parse(text.Text);
                    text.Text = "";
                }

            }
            else
            {
                rez();
                text.Text = "";
            }
            apl = 0;
            ami = 1;
            ade = 0;
            aum = 0;
        }
        private void um_Click(object sender, RoutedEventArgs e)//Добавляет умножение в уравнение
        {
            if (per == 0)
            {
                if (double.TryParse(text.Text, out double vt))
                {
                    per = double.Parse(text.Text);
                    text.Text = "";
                }
            }
            else
            {
                rez();
                text.Text = "";
            }
            apl = 0;
            ami = 0;
            ade = 0;
            aum = 1;

        }
        private void de_Click(object sender, RoutedEventArgs e)//Добавляет деление в уравнение
        {
            if (per == 0)
            {
                if (double.TryParse(text.Text, out double vt))//Проверяет двойное нажатие, чтобы не ломалось
                {
                    per = double.Parse(text.Text);
                    text.Text = "";
                }
            }
            else
            {
                rez();
                text.Text = "";
            }
            apl = 0;
            ami = 0;
            ade = 1;
            aum = 0;
        }

        private void ra_Click(object sender, RoutedEventArgs e)//Запускает rez, добавляет равно и добавляет результат
        {
            rez();
            if (zapis == 1)
            {
                znak = "=";
                historiya += znak;
                znak = "";
                historiya += re;
                history.Items.Add(historiya);
                udal += 1;
                historiya = "";
                posleravno = 1;
            }
        }

        private void vikl_Checked(object sender, RoutedEventArgs e)//Кнопка выключить, тут оно убирает текстовый блок
        {
            history.Visibility = Visibility.Hidden;
            back.Visibility = Visibility.Hidden;
            och.Visibility = Visibility.Hidden;
            zap.Visibility = Visibility.Hidden;
        }

        private void vkl_Checked(object sender, RoutedEventArgs e)//Кнопка включть, тут оно добавляет текстовый блок
        {
            history.Visibility = Visibility.Visible;
            back.Visibility = Visibility.Visible;
            och.Visibility = Visibility.Visible;
            zap.Visibility = Visibility.Visible;
        }

        private void zap_Checked(object sender, RoutedEventArgs e)//Проверка включена ли запись
        {
            zapis = 1;
        }

        private void zap_Unchecked(object sender, RoutedEventArgs e)//Проверка включена ли запись
        {
            zapis = 0;
        }

        private void och_Click(object sender, RoutedEventArgs e)//Очищение записи
        {
            history.Items.Clear();
            udal = -1;
        }

        private void back_Click(object sender, RoutedEventArgs e)//Очищение последней записи
        {
            if (udal == -1)
            {

            }
            else
            {
                history.Items.RemoveAt(udal);
                udal -= 1;
            }

        }
    }
}