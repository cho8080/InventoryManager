using Microsoft.Data.SqlClient;  // SqlDataAdapter(DB에서 표를 가져오는 도구)를 쓰려고 추가
using System.Data;               // DataTable(메모리 속 표)을 쓰려고 추가
using System.Reflection.Metadata;

namespace InventoryManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 디자이너 화면에 배치한 버튼·표 같은 컨트롤을 실제로 만든다.
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            // DB에 연결한다. 우리가 만든 Db 클래스의 Open()이 연결을 열어서 돌려준다.
            // using: 이 함수가 끝나면 연결을 자동으로 닫는다.
            using var conn = Db.Open();

            // WHERE ItemName LIKE @keyword: 품목 이름이 @keyword 패턴과 맞는 것만 가져온다.
            // @keyword: 검색어가 들어갈 빈칸(파라미터). 아직 값이 비어 있다.
            using var adapter = new SqlDataAdapter("SELECT ItemCode, ItemName, CategoryName, Unit, UnitPrice " +
                "FROM Items "
                + "JOIN Categories ON Items.CategoryId = Categories.CategoryId "
                + "WHERE ItemName LIKE @keyword", conn);

            // 1. adapter에서
            // 2.조회 명령을 담당하는 SelectCommand를 가져오고
            // 3.그 명령 객체의 Parameters에
            // 4.검색어를 추가하는 것.
            adapter.SelectCommand.Parameters.AddWithValue("@keyword", "%" + textBox1.Text.Trim() + "%");

            // DataTable: 프로그램 메모리 안에 만드는 빈 표. 여기에 DB 결과를 담는다.
            var table = new DataTable();

            // Fill: SQL을 실행하고, 결과를 table에 채운다.
            adapter.Fill(table);

            // DataSource: 표 컨트롤(dgvItems)에 보여 줄 데이터를 지정한다.
            // table을 넣으면 칸 이름과 내용이 자동으로 화면에 그려진다.
            dgvItems.DataSource = table;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 입력칸 중 하나라도 비어 있으면 안내하고 끝낸다.
            if (txtCode.Text == "" || txtName.Text == "" || txtCategory.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("모든 칸을 입력해주세요.");
                return;
            }

            try
            {
                // Db.Open() : DB에 연결한다. using은 함수가 끝나면 연결을 닫아 준다.
                using var conn = Db.Open();

                // 실행할 SQL. 두 문장을 ;로 이어서 한 번에 실행한다.
                // 1) Items 표에 새 품목을 넣는다. 단위는 'EA', 안전재고는 0으로 고정한다.
                // 2) Stock 표에 그 품목의 재고 줄을 수량 0으로 만든다.
                string sql = 
                    "SET XACT_ABORT ON; " +  // 오류가 나면 바로 중단하고 롤백한다.
                    "BEGIN TRAN; " + // BEGIN TRAN : 여기서부터 한 묶음(트랜잭션)을 시작한다.
                    "INSERT INTO Items (ItemCode, ItemName, CategoryId, Unit, UnitPrice, SafetyStock)" +
                    "VALUES (@code, @name, @category, 'EA', @price, 0);" +
                    "INSERT INTO Stock (ItemId, Quantity) VALUES (SCOPE_IDENTITY(), 0);"+
                    "COMMIT"; // COMMIT : 묶음 안의 SQL이 전부 성공했으면 DB에 확정한다.

                // new SqlCommand(sql, conn) : 이 연결(conn)로 이 SQL(sql)을 실행할 명령을 만든다.

                // AddWithValue("@code", 품목코드 입력값) : SQL의 @code 자리에 입력값을 넣는다.
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@code", txtCode.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@category", txtCategory.Text.Trim());
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text.Trim()));

                // ExecuteNonQuery() : SQL을 실행한다. 
                cmd.ExecuteNonQuery();

                MessageBox.Show("등록 성공!");
            }
            catch (SqlException ex)
            {
                // ex.Number : SQL Server가 알려 주는 오류 번호. 2627은 "중복 값이라 넣을 수 없음".
                if (ex.Number == 2627)
                    MessageBox.Show("이미 있는 품목코드입니다.");
                else
                    MessageBox.Show($"등록 실패: {ex.Message}");
            }
            catch (Exception ex)
            {
                // DB 오류가 아닌 다른 오류도 프로그램이 꺼지지 않게 보여 준다.
                MessageBox.Show($"등록 실패: {ex.Message}");
            }
        }
    }
}