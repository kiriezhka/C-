using System.Text;

namespace texttrainer
{
    
    public partial class Form1 : Form
    {
        
        StringBuilder sb = new StringBuilder();
        public Form1()
        {
            InitializeComponent();
            
        }
        int ch = 0;
        int i = 0;
        int i1 = 0;
        int speed = 0;
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            i1++;
            i++;
            
            if (char.IsSymbol(e.KeyChar))
            {
                StringBuilder sb = new StringBuilder();
                StringBuilder sb2 = new StringBuilder(" ");
                speed += 1;


                sb.Append(e.KeyChar);
                sb[0] = ' ';
                textBox1.Text = sb.ToString();
                
                
                    if (textBox2.Text[0] == e.KeyChar)
                    {
                        progressBar1.PerformStep();

                        textBox2.Text = textBox2.Text.Remove(0, 1);
                    }
                    else
                    {
                        i++;
                        label1.Text = "" + i;
                    }
                
                
            }






        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
          
            foreach(Button button in groupBox1.Controls)
            {
                
                

                    
                    if ("" + char.ToUpper(textBox2.Text.FirstOrDefault()) == button.Text)
                    {


                         if(textBox2.Text.FirstOrDefault() == '!' || textBox2.Text.FirstOrDefault() == '@' || textBox2.Text.FirstOrDefault() == '#' || textBox2.Text.FirstOrDefault() == '$' || textBox2.Text.FirstOrDefault() == '%' || textBox2.Text.FirstOrDefault() == '^' || textBox2.Text.FirstOrDefault() == '&' || textBox2.Text.FirstOrDefault() == '*' || textBox2.Text.FirstOrDefault() == '(' || textBox2.Text.FirstOrDefault() == ')')
                    {
                        button24.BackColor = Color.Red;
                    }
                         button.BringToFront();
                         button.BackColor = Color.Red;
                         
                    }
                  
                    
                    
                   
                    
                    else
                    {


                    button.BackColor = Color.White;
                      
                    }


                if (textBox2.Text.FirstOrDefault() == '!' || textBox2.Text.FirstOrDefault() == '@' || textBox2.Text.FirstOrDefault() == '#' || textBox2.Text.FirstOrDefault() == '$' || textBox2.Text.FirstOrDefault() == '%' || textBox2.Text.FirstOrDefault() == '^' || textBox2.Text.FirstOrDefault() == '&' || textBox2.Text.FirstOrDefault() == '*' || textBox2.Text.FirstOrDefault() == '(' || textBox2.Text.FirstOrDefault() == ')')
                {
                    button24.BackColor = Color.Red;
                }

            }
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            i++;
            
            if (char.IsLetter((char)e.KeyCode) || char.IsNumber((char)e.KeyCode) || char.IsPunctuation((char)e.KeyCode) || e.KeyCode == Keys.Space)
            {
                
               
                
                speed += 1;
                label5.Text = textBox1.Text;
                textBox1.Text = sb.ToString();
                
                
                
                
                
                    if (textBox2.Text.FirstOrDefault() == label5.Text.FirstOrDefault())
                    {
                        progressBar1.PerformStep();
                        
                        textBox2.Text = textBox2.Text.Remove(0, 1);
                    }
                    else
                    {

                        i++;
                        i -= 2;
                        label1.Text = "" + i;
                    }
                
                
            }
            if(textBox2.Text.Length == 0)
            {
                MessageBox.Show("Вы прошли");
                buttoStart.Enabled = true;
                textBox1.Enabled = false;
                label1.Text = "0";
                label2.Text = "0";
                textBox2.Text = " ";
                timer1.Stop();
                progressBar1.Value = 0;
                return;

            }
           
           
           
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            timer2.Start();
            textBox1.Focus();
            if(trackBar1.Value == 0)
            {
                buttoStart.Enabled = false;
                textBox1.Enabled = true;
                textBox2.Text = "ab ha jrh aj wh aj nt ha jw nht jan jthan jwn jtkan tj wqjy naknf";

                timer1.Start();
                timer2.Start();
                progressBar1.Maximum = textBox2.Text.Length;
            }
            else if(trackBar1.Value == 1)
            {
                buttoStart.Enabled = false;
                textBox1.Enabled = true;
                textBox2.Text = "ab1 213b ja n5 k18 nj71n 958 n17n 713 91723n janhr Jnaj83";
                if (checkBox1.Checked == true)
                {
                    textBox2.Text = textBox2.Text.ToLower();
                }
                timer1.Start();
                timer2.Start();
                progressBar1.Maximum = textBox2.Text.Length;
            }
            else if (trackBar1.Value == 2)
            {
                
                buttoStart.Enabled = false;
                textBox1.Enabled = true;
                textBox2.Text = $"`/.,';][\\ bBFHAYW KANW ja n jtman t kajw ufm ][ 12 e. a mr hna sd";
                if (checkBox1.Checked == true)
                {
                    textBox2.Text = textBox2.Text.ToLower();
                }
                timer1.Start();
                timer2.Start();
                progressBar1.Maximum = textBox2.Text.Length;
            }
            else if (trackBar1.Value == 3)
            {
                buttoStart.Enabled = false;
                textBox1.Enabled = true;
                textBox2.Text = "On seashore far a green oak towers, And to it with a gold chain bound, A learned cat whiles away the hours By walking slowly round and round. To right he walks, and sings a ditty; To left he walks, and tells a tale... A strange place! There a mermaid sits in A tree; there prowls a sprite; on trails Unknown to man move beasts unseen by His eyes; there stands on chicken feet, Without a door or e’en a window, A tiny hut, a hag’s retreat. Both wood and valley there are teeming With wondrous things... When dawn comes, gleaming Waves o’er the sands and grasses creep, And from the clear and shining water Step thirty goodly knights escorted By their old tutor, of the deep An ancient dweller... There a dreaded Tsar by a prince is captive ta'en; There, as all watch, for cloud banks headed, Across the sea and o'er the plain, A mage a warrior bears. There, weeping, A young princess sits in a cell, And Grey Wolf serves her very well. There, in a mortar, onward sweeping All of itself, beneath the skies The wicked Baba-Yaga flies There Tsar Koshchei o’er his hoard withers... A smell of Russ! Of Russ all breathes there!... There once was I, and the learned cat, As near him ‘neath the oak I sat And drank of sweet mead at my leisure, Told me full many a tale... With pleasure These tales of his do I recall And here and now will share with all...";
                if (checkBox1.Checked == true)
                {
                    textBox2.Text = textBox2.Text.ToLower();
                }
                timer1.Start();
                timer2.Start();
                progressBar1.Maximum = textBox2.Text.Length;
            }
            else if (trackBar1.Value == 4)
            {
                buttoStart.Enabled = false;
                textBox1.Enabled = true;
                textBox2.Text = "ajrhn H123&&@^!MN AJjd ijt &!^# JAM A9 *& Kmsand (*@#!m qjds asm *&@#@!M m8w84 12hn";
                {
                    textBox2.Text = textBox2.Text.ToLower();
                }
                timer1.Start();
                timer2.Start();
                progressBar1.Maximum = textBox2.Text.Length;
            }
        }

        private void button34_Click(object sender, EventArgs e)
        {
            timer2.Stop();
            label2.Text = "0";
            buttoStart.Enabled = true;
            textBox1.Enabled = false;
            label1.Text = "0";
            label2.Text = "0";
            textBox2.Text = " ";
            timer1.Stop();
            timer2.Stop();
            progressBar1.Value = 0;
            foreach (Button bt in groupBox1.Controls)
            {
                bt.BackColor = Color.White;
            }

        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            ch++;
            speed = Convert.ToInt32((i1 * 60) / ch);
           
           
            label2.Text = "Speed = " + speed + "ch/min";

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}