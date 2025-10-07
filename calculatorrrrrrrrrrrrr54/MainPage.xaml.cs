using System.ComponentModel;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace calculatorrrrrrrrrrrrr54
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        int operation = 0;
        private string countstring = "";
        public string HistoryString
        {
            get => historyString;
            set
            {
                historyString = value;
                Signal();
            }
        }

        private double firstNumber = 0;
        private double secondNumber = 0;
        private string historyString = "";

        public int schetequal = 0;

        public double FirstNumber { get => firstNumber; set { firstNumber = value; Signal(); } }
        public double SecondNumber { get => secondNumber; set { secondNumber = value; Signal(); } }
        public string Countstring
        {
            get => countstring;
            set
            {
                countstring = value;
                Signal();
            }
        }
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void CClick(object sender, EventArgs e)
        {
            FirstNumber = 0;
            SecondNumber = 0;
            Countstring = "";
            HistoryString = "";
        }

        private void PlusClick(object sender, EventArgs e) 
        {
            double.TryParse(Countstring, out firstNumber);
            operation = 1;
            Countstring = "";
            HistoryString = FirstNumber.ToString();
        }

        private void MinusClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            operation = 2;
            Countstring = "";
            HistoryString = FirstNumber.ToString();
        }

        private void PrecentClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out secondNumber);
            double precentNumber = FirstNumber * SecondNumber / 100;
            Countstring = precentNumber.ToString();
            HistoryString = FirstNumber.ToString();
        }

        private void DivideClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            operation = 3;
            Countstring = "";
            HistoryString = FirstNumber.ToString();
        }
         
        private void Button7Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "7";
        }

        private void Button8Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "8";
        }

        private void Button9Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "9";
        }

        private void Button4Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "4";
        }

        private void Button5Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "5";
        }

        private void Button6Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "6";
        }

        private void Button1Click(object sender, EventArgs e)
        {
            if(schetequal ==1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "1";
        }

        private void Button2Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "2";
        }

        private void Button3Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "3";
        }

        private void Button0Click(object sender, EventArgs e)
        {
            if (schetequal == 1)
            {
                schetequal = 0;
                Countstring = "";
            }
            Countstring += "0";
        }

        private void DecimalClick(object sender, EventArgs e)
        {
            Countstring = "";
        }

        private void EqualClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out secondNumber);

            switch (operation)
            {
                case 1: double equalss = FirstNumber + SecondNumber; Countstring = equalss.ToString(); break;
                case 2: equalss = FirstNumber - SecondNumber; Countstring = equalss.ToString(); break;
                case 3: equalss = FirstNumber / SecondNumber; Countstring = equalss.ToString(); break;
                case 4: equalss = FirstNumber * SecondNumber; Countstring = equalss.ToString(); break;
       



            }
            schetequal = 1;
            FirstNumber = 0;
            SecondNumber = 0;
            HistoryString = "";
            

        }

        

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void Signal([CallerMemberName] string prop = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        private void MultiplyClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            operation = 4;
            Countstring = "";
            HistoryString = FirstNumber.ToString();
        }

        private void StepenClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            double newnumber = FirstNumber * FirstNumber;
            Countstring = newnumber.ToString();
            HistoryString = FirstNumber.ToString();
        }

        private void CubeClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            double newnumber = FirstNumber * FirstNumber * FirstNumber;
            Countstring = newnumber.ToString();
            HistoryString = FirstNumber.ToString();
        }

        private void SQRTcLICK(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            double newnumber = Math.Sqrt(FirstNumber);
            Countstring = newnumber.ToString();
            HistoryString = FirstNumber.ToString();
        }

        private void DrobClick(object sender, EventArgs e)
        {
            double.TryParse(Countstring, out firstNumber);
            double newnumber = 1 / (FirstNumber);
            Countstring = newnumber.ToString();
            HistoryString = FirstNumber.ToString();
        }

        private void PlusMinusClick(object sender, EventArgs e)
        {
     
            if (operation ==1)
            {
                operation = 2;
            }
            else
                    {
                operation = 1;
            }
        }

        private void CEClick(object sender, EventArgs e)
        {
      
            Countstring = "";
        }

        private void xⁿclick(object sender, EventArgs e)
        {

            var minusconec = Countstring.ToCharArray();
            string newstr = "";
            for (int i = 0; i < minusconec.Length; i++)
            {
                if (i < minusconec.Length - 1)
                {
                    newstr += minusconec[i];
                }
            }

            Countstring = newstr;

        }
    }
}
