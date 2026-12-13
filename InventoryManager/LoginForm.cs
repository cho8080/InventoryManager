using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManager
{
    // Form을 상속받으면 창(윈도우) 하나가 된다.
    public class LoginForm : Form
    {
        // 화면에 올릴 컨트롤들. new()로 미리 만들어 둔다.
        private readonly TextBox txtLoginId = new();   // 아이디 입력칸
        private readonly TextBox txtPassword = new();  // 비밀번호 입력칸
        private readonly Button btnLogin = new();      // 로그인 버튼

        // 로그인에 성공한 사용자 정보.
        // 밖(Program.cs)에서는 읽기만 하고, 값 설정은 이 클래스 안에서만 한다.
        // AppUser? 의 ?: 값이 없을 수도 있음(null 가능)을 뜻한다.
        public AppUser? LoggedInUser { get; private set; }

        // 생성자: 창이 만들어질 때 한 번 실행. 여기서 화면을 구성한다.
        public LoginForm()
        {
            Text = "로그인 - 재고 관리";                    // 창 제목
            ClientSize = new Size(320, 170);                // 창 안쪽 크기 (가로, 세로)
            FormBorderStyle = FormBorderStyle.FixedDialog;  // 창 크기 조절 불가
            MaximizeBox = false;                            // 최대화 버튼 숨김
            MinimizeBox = false;                            // 최소화 버튼 숨김
            StartPosition = FormStartPosition.CenterScreen; // 화면 가운데에 띄움

            // Label: 글자만 보여 주는 컨트롤. Location은 창 왼쪽 위 기준 좌표.
            var lblId = new Label { Text = "아이디", Location = new Point(30, 30), AutoSize = true };
            txtLoginId.Location = new Point(110, 27);
            txtLoginId.Width = 170;

            var lblPw = new Label { Text = "비밀번호", Location = new Point(30, 70), AutoSize = true };
            txtPassword.Location = new Point(110, 67);
            txtPassword.Width = 170;
            txtPassword.UseSystemPasswordChar = true;  // 입력한 글자를 ●●●로 가림

            btnLogin.Text = "로그인";
            btnLogin.Location = new Point(110, 110);
            btnLogin.Size = new Size(170, 32);

            // 버튼을 클릭하면 BtnLogin_Click 함수가 실행되도록 연결.
            // 유니티의 button.onClick.AddListener(...)와 같은 개념.
            btnLogin.Click += BtnLogin_Click;

            // 만든 컨트롤들을 창에 올린다. 이걸 안 하면 화면에 안 보인다.
            Controls.AddRange(new Control[] { lblId, txtLoginId, lblPw, txtPassword, btnLogin });

            // 엔터 키를 누르면 이 버튼을 누른 것처럼 동작.
            AcceptButton = btnLogin;
        }

        // ✍️ 여기에 BtnLogin_Click 메서드를 직접 칠 거예요 (아래 '직접 치기' 2번)
    }
}