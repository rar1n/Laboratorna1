namespace laboratorna1
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string inp = tb1.Text;
            int ind = inp.IndexOf('.');
            if (ind != -1 && ind < inp.Length - 1)
            {
                int cnt = inp.Length - ind - 1;
                rslt1.Text = cnt.ToString();
            }
            else
            {
                rslt1.Text = "Крапка відсутня або вона в кінці рядка";
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            string s = tb21.Text;
            string s1 = tb22.Text;
            string s2 = tb23.Text;
            int ind2 = s.IndexOf(s1);
            if (ind2 != -1)
            {
                string rslt21 = s.Remove(ind2, s1.Length).Insert(ind2, s2);
                rslt2.Text = rslt21;
            }
            else
            {
                rslt2.Text = "Підрядок для заміни не знайдено";
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            string inp3 = tb3.Text;
            string[] words = inp3.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string rslt31 = "";
            bool f = false;
            foreach (string word in words)
            {
                if (word.EndsWith("ing"))
                {
                    f = true;
                    rslt31 += word.Substring(0, word.Length - 3) + "ed ";
                }
                else
                {
                    rslt31 += word + " ";
                }
            }
            if (f)
                rslt3.Text = rslt31.Trim();
            else
                rslt3.Text = "Слів із закінченням 'ing' не знайдено";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            string inp4 = tb4.Text;
            string[] words = inp4.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string rslt41 = "";
            foreach (string word in words)
            {
                string cw = word.ToLower();
                string rv = new string(cw.Reverse().ToArray());
                if (cw == rv)
                    rslt41 += word + " ";
            }
            if (!string.IsNullOrEmpty(rslt41))
                rslt4.Text = rslt41.Trim();
            else
                rslt4.Text = "Симетричних слів не знайдено";
        }
    }
}
