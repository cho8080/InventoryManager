using System.Data;                    // SqlDbType(파라미터 자료형)을 쓰기 위해
using System.Security.Cryptography;   // SHA256 해시, FixedTimeEquals를 쓰기 위해
using System.Text;                    // Encoding(문자열 → 바이트 변환)을 쓰기 위해
using Microsoft.Data.SqlClient;       // SqlCommand 등 MSSQL 접속 클래스를 쓰기 위해

namespace InventoryManager
{
    // 로그인 관련 로직만 모아 둔 클래스.
    // static: 객체를 만들지 않고 AuthService.Login(...)처럼 바로 호출할 수 있다.
    // internal: 이 프로젝트 안에서만 쓸 수 있다.
    internal static class AuthService
    {
        // ✍️ 여기에 Login 메서드를 직접 칠 거예요 (아래 '직접 치기' 1번)
        public static AppUser? Login(string loginId, string password)
        {
            const string sql = @"
                SELECT UserId, LoginId, UserName, Role, PasswordHash, Salt
                FROM Users
                WHERE LoginId = @loginId AND IsActive = 1";

            // [1] DB 연결을 연다. using: 함수가 끝나면 연결을 자동으로 닫는다.
            using var conn = Db.Open();

            // [2] 실행할 명령을 만든다. (어떤 SQL을, 어떤 연결로)
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@LoginId", SqlDbType.NVarChar, 30).Value = loginId;

            // [4] SQL을 실행하고 결과를 한 줄씩 읽을 수 있는 reader를 받는다.
            //     여러 행 조회 → ExecuteReader / 값 하나 → ExecuteScalar / INSERT·UPDATE → ExecuteNonQuery
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null; // 아이디가 없으면 null 반환

            // DB에 저장된 해시와 salt를 꺼낸다.
            // reader["컬럼명"]: 그 컬럼의 값. object로 나오기 때문에 (byte[])로 형변환한다.
            byte[] storedHash = (byte[])reader["PasswordHash"];



        }

        // 비밀번호를 해시로 바꾸는 함수.
        // DB 생성 스크립트의 HASHBYTES('SHA2_256', ...)와 똑같은 결과가 나와야
        // 저장된 해시와 비교할 수 있다.
        public static byte[] HashPassword(Guid salt, string password)
        {
            // SQL Server는 GUID를 대문자 문자열로 바꾸므로 C#에서도 대문자로 맞춘다.
            // 그 뒤에 비밀번호를 이어 붙인다. (salt + 비밀번호)
            string text = salt.ToString().ToUpperInvariant() + password;

            // Encoding.Unicode = UTF-16. SQL의 NVARCHAR와 같은 방식으로 바이트로 바꾼다.
            // SHA256.HashData: 바이트 배열을 SHA-256 해시(32바이트)로 만든다.
            return SHA256.HashData(Encoding.Unicode.GetBytes(text));
        }
    }
}