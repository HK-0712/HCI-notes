
namespace CsharpLab1b
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Size = new Size(600, 800);

            label1.Text = "Hello, World!";
            label1.ForeColor = Color.DarkOrange;
            label1.Font = new Font("Arial", 24, FontStyle.Bold);

            button1.Location = new Point(
                this.Width / 2 - button1.Width / 2, // this = Form1
                this.Height / 2 - button1.Height / 2
                );
            button1.Text = "Click Me!";
            button1.Click += Button1_Click;

            string btn_text = button1.Text;

            textBox1.PlaceholderText = "Enter text here...";
            textBox2.UseSystemPasswordChar = true;
            textBox3.Multiline = true;
            textBox3.Width = 200;
            textBox3.Height = 60;

            comboBox1.Items.Add("Tuen Mun");
            comboBox1.Items.Add("Yuen Long");
            comboBox1.Items.Add("Tin Shui Wai");
            comboBox1.Items.Add("Hung Shui Kiu");

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            //comboBox1.SelectedIndex = 0;  // Default selection
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;

            listBox1.Items.Add("Monday");
            listBox1.Items.Add("Tuesday");
            listBox1.Items.Add("Wednesday");
            listBox1.Items.Add("Thursday");
            listBox1.Items.Add("Friday");
            listBox1.Items.Add("Saturday");
            listBox1.Items.Add("Sunday");
            listBox1.SelectionMode = SelectionMode.MultiExtended;

            listBox1.SelectedIndexChanged += ListBox1_SelectedIndexChanged;

            groupBox1.Text = "Gender";
            radioButton1.Text = "Male";
            radioButton1.CheckedChanged += RadioButton1_CheckedChanged;
            radioButton2.CheckedChanged += RadioButton1_CheckedChanged;
            radioButton3.CheckedChanged += RadioButton1_CheckedChanged;

            checkBox1.CheckedChanged += CheckBox1_CheckedChanged;

            checkBox2.ThreeState = true;
            checkBox2.CheckedChanged += CheckBox2_CheckedChanged;

            pictureBox1.Image = Image.FromFile("Image1.jpg");
            pictureBox2.Image = Image.FromFile("Image1.jpg");
            pictureBox3.Image = Image.FromFile("Image1.jpg");
            pictureBox4.Image = Image.FromFile("Image1.jpg");
            pictureBox5.Image = Image.FromFile("Image1.jpg");

            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.SizeMode = PictureBoxSizeMode.AutoSize;

            pictureBox3.Size = new Size(300, 400);
        }

        private void CheckBox2_CheckedChanged(object? sender, EventArgs e)
        {
            switch (checkBox2.CheckState)
            {
                case CheckState.Unchecked:
                    MessageBox.Show("Checkbox is unchecked");
                    break;
                case CheckState.Checked:
                    MessageBox.Show("Checkbox is checked");
                    break;
                case CheckState.Indeterminate:
                    MessageBox.Show("Checkbox is indeterminate");
                    break;
            }
        }

        private void CheckBox1_CheckedChanged(object? sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                MessageBox.Show("Checkbox is checked");
            }
            else
            {
                MessageBox.Show("Checkbox is unchecked");
            }
        }

        private void RadioButton1_CheckedChanged(object? sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {

            }
            else if (radioButton2.Checked)
            {

            }
            else { }
        }

        private void ListBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Handle both single- and multi-select ListBox modes.
            if (listBox1.SelectedItems.Count > 0)
            {
                var selectedText = string.Join(", ",
                    listBox1.SelectedItems.Cast<object>().Select(i => i?.ToString() ?? string.Empty));
                MessageBox.Show("Selected item(s): " + selectedText);
            }
            else
            {
                MessageBox.Show("No item selected");
            }
        }

        private void ComboBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            MessageBox.Show("You selected: " + comboBox1.Text);
        }

        private void Button1_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Button Clicked!");
        }
    }
}
