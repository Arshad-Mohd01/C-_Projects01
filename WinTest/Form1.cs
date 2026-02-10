using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int k = add1(10, 12);
            MessageBox.Show(k.ToString());
        }
        static int add1(int a,int b)
        {
            while (b != 0)
            {
                int c = a & b;
                a = a ^ b;
                b = c << 1;
            }
            return a;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] arr = { 12, 35, 1, 10, 34, 1 };
           //MessageBox.Show(n2dLargest(arr));
            int x = n2dLargest(arr);
        }
         static int n2dLargest(int[] arr)
        {
            int n = arr.Length;
            int largest = -1, secondLargest = -1;

            // Finding the largest element
            for (int i = 0; i < n; i++)
            {
                if (arr[i] > largest)
                    largest = arr[i];
            }

            // Finding the second largest element
            for (int i = 0; i < n; i++)
            {

                // Update second largest if the current element is greater
                // than second largest and not equal to the largest
                if (arr[i] > secondLargest && arr[i] != largest)
                {
                    secondLargest = arr[i];
                }
            }
            return secondLargest;
        }


    }
}
