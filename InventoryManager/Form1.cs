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
    }
}