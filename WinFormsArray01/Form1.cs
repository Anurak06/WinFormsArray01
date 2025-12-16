namespace WinFormsArray01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            // เคลียร์ข้อความเก่าใน TextBox ก่อน
            textBox1.Clear();

            // ประกาศ Array 2 มิติแบบ jagged array
            int[][] MyArr = new int[][]
            {
                new int[] { 1, 3, 5, 7, 9 },
                new int[] { 0, 2, 4, 6 },
                new int[] { 11, 22 }
            };

            // วนลูปแต่ละแถวของ Array
            for (int i = 0; i < MyArr.Length; i++)
            {
                int sum = 0; // เก็บผลรวมของแต่ละชุด

                // วนลูปค่าภายในแต่ละแถว
                for (int j = 0; j < MyArr[i].Length; j++)
                {
                    textBox1.AppendText(MyArr[i][j] + " ");
                    sum += MyArr[i][j];
                }

                // ขึ้นบรรทัดใหม่
                textBox1.AppendText(Environment.NewLine);

                // แสดงผลรวม
                textBox1.AppendText("Sum = " + sum);
                textBox1.AppendText(Environment.NewLine);

                // แสดงข้อความจบชุด
                textBox1.AppendText("---end---");
                textBox1.AppendText(Environment.NewLine);
            }
        }
    }
}
