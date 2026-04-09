namespace BurgerKiosk
{
    public partial class Form1 : Form
    {
        private CheckBox[] _checkBoxes;

        public Form1()
        {
            InitializeComponent();
            lblPrice.Text = "총 합계 : 0원";

            // 과제3: Enter키로 주문하기 버튼 실행
            this.AcceptButton = btnOrder;

            // 과제3: CheckBox 방향키 이동 설정
            _checkBoxes = new[] { chkPotato, chkCola, chkCheese, chkSauce };
            foreach (var chk in _checkBoxes)
            {
                chk.PreviewKeyDown += Chk_PreviewKeyDown;
                chk.KeyDown += Chk_KeyDown;
            }

            // 과제3: 시작 포커스를 첫 번째 메뉴(햄버거)로 설정 (체크 없이)
            this.Shown += (_, _) =>
            {
                rdoHam.Select();
                rdoHam.Checked = false;
            };
        }

        // 방향키를 InputKey로 인식하게 해서 KeyDown에서 처리 가능하게 함
        private void Chk_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
                e.IsInputKey = true;
        }

        // 방향키로 CheckBox 간 포커스 이동
        private void Chk_KeyDown(object sender, KeyEventArgs e)
        {
            int idx = Array.IndexOf(_checkBoxes, (CheckBox)sender);
            if (e.KeyCode == Keys.Down && idx < _checkBoxes.Length - 1)
                _checkBoxes[idx + 1].Focus();
            else if (e.KeyCode == Keys.Up && idx > 0)
                _checkBoxes[idx - 1].Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void lboOrderList_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void lbl_Click(object sender, EventArgs e)
        {
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {

            if (!rdoHam.Checked && !rdoBul.Checked && !rdoChi.Checked)
            {
                lblPrice.ForeColor = Color.Red;
                lblPrice.Text = "메뉴를 선택하세요.";
                return;
            }

            lstOrder.Items.Clear();
            int totalCost = 0;


            if (rdoHam.Checked)
            {
                totalCost += 5000;
                lstOrder.Items.Add("햄버거 5,000원");
            }
            else if (rdoBul.Checked)
            {
                totalCost += 4000;
                lstOrder.Items.Add("불고기버거 4,000원");
            }
            else if (rdoChi.Checked)
            {
                totalCost += 3000;
                lstOrder.Items.Add("치킨버거 3,000원");
            }

            // 추가 옵션 (CheckBox - 복수 선택)
            if (chkPotato.Checked)
            {
                totalCost += 3500;
                lstOrder.Items.Add("감자튀김 3,500원");
            }
            if (chkCola.Checked)
            {
                totalCost += 2500;
                lstOrder.Items.Add("콜라 2,500원");
            }
            if (chkCheese.Checked)
            {
                totalCost += 1500;
                lstOrder.Items.Add("치즈 추가 1,500원");
            }
            if (chkSauce.Checked)
            {
                totalCost += 500;
                lstOrder.Items.Add("소스 추가 500원");
            }

            lblPrice.ForeColor = Color.FromArgb(255, 128, 0);
            lblPrice.Text = "총 금액 : " + totalCost.ToString("N0") + "원";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            rdoHam.Checked = false;
            rdoBul.Checked = false;
            rdoChi.Checked = false;
            chkPotato.Checked = false;
            chkCola.Checked = false;
            chkCheese.Checked = false;
            chkSauce.Checked = false;
            lstOrder.Items.Clear();
            lblPrice.ForeColor = Color.FromArgb(255, 128, 0);
            lblPrice.Text = "총 합계 : 0원";
        }
    }
}
