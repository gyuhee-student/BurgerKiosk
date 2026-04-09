using System;
using System.Drawing;
using System.Windows.Forms;

namespace BurgerKiosk
{
    public partial class Form1 : Form
    {
        private readonly RadioButton[] _radioButtons;
        private readonly CheckBox[] _checkBoxes;
        private readonly Control[] _tabOrder;
        private int _focusIdx = 0; // 현재 탭 순서상 포커스 위치

        public Form1()
        {
            InitializeComponent();
            lblPrice.Text = "총 합계 : 0원";

            // 과제3 관련 설정
            this.AcceptButton = btnOrder;
            _radioButtons = new[] { rdoHam, rdoBul, rdoChi };
            _checkBoxes = new[] { chkPotato, chkCola, chkCheese, chkSauce };
            _tabOrder = new Control[] { rdoHam, chkPotato, chkCola, chkCheese, chkSauce, btnOrder, btnReset };

            for (int i = 0; i < _tabOrder.Length; i++)
            {
                int captured = i;
                _tabOrder[i].GotFocus += (s, e) => _focusIdx = captured;
            }
            rdoBul.GotFocus += (s, e) => _focusIdx = 0;
            rdoChi.GotFocus += (s, e) => _focusIdx = 0;

            // 과제4: 실시간 업데이트 이벤트 연결
            foreach (var rdo in _radioButtons)
                rdo.CheckedChanged += (s, e) => UpdateOrderSummary();
            foreach (var chk in _checkBoxes)
                chk.CheckedChanged += (s, e) => UpdateOrderSummary();

            this.Shown += (_, _) =>
            {
                rdoHam.Focus();
                rdoHam.Checked = false;
            };
        }

        // 과제4: 실시간 정보 갱신 메서드
        private void UpdateOrderSummary()
        {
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

            if (totalCost == 0 && !rdoHam.Checked && !rdoBul.Checked && !rdoChi.Checked)
            {
                lblPrice.ForeColor = Color.Red;
                lblPrice.Text = "메뉴를 선택하세요.";
            }
            else
            {
                lblPrice.ForeColor = Color.FromArgb(255, 128, 0);
                lblPrice.Text = "총 금액 : " + totalCost.ToString("N0") + "원";
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x0100;
            if (msg.Msg != WM_KEYDOWN)
                return base.ProcessCmdKey(ref msg, keyData);

            for (int i = 0; i < _radioButtons.Length; i++)
            {
                if (!_radioButtons[i].Focused) continue;
                if (keyData == Keys.Down && i < _radioButtons.Length - 1) { _radioButtons[i + 1].Focus(); return true; }
                if (keyData == Keys.Up && i > 0) { _radioButtons[i - 1].Focus(); return true; }
                break;
            }
            for (int i = 0; i < _checkBoxes.Length; i++)
            {
                if (!_checkBoxes[i].Focused) continue;
                if (keyData == Keys.Down && i < _checkBoxes.Length - 1) { _checkBoxes[i + 1].Focus(); return true; }
                if (keyData == Keys.Up && i > 0) { _checkBoxes[i - 1].Focus(); return true; }
                break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Tab || keyData == (Keys.Tab | Keys.Shift))
            {
                bool forward = keyData == Keys.Tab;
                int next = forward ? (_focusIdx + 1) % _tabOrder.Length : (_focusIdx - 1 + _tabOrder.Length) % _tabOrder.Length;
                _tabOrder[next].Focus();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (!rdoHam.Checked && !rdoBul.Checked && !rdoChi.Checked)
            {
                lblPrice.ForeColor = Color.Red;
                lblPrice.Text = "메뉴를 선택하세요.";
                return;
            }
            
            lblPrice.ForeColor = Color.Blue;
            lblPrice.Text = "주문이 완료되었습니다!";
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

        // 디자이너에서 생성된 빈 핸들러들 (삭제하면 에러날 수 있음)
        private void label1_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void lboOrderList_SelectedIndexChanged(object sender, EventArgs e) { }
        private void radioButton3_CheckedChanged(object sender, EventArgs e) { }
        private void lbl_Click(object sender, EventArgs e) { }
    }
}
