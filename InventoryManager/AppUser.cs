using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManager
{
    // record: 데이터를 담는 용도의 간단한 클래스.
    // 괄호 안에 쓴 값들이 자동으로 생성자 매개변수 + 읽기 전용 속성이 된다.
    // 로그인한 사용자 정보를 화면끼리 주고받을 때 사용.
    public record AppUser(int UserId, string LoginId, string UserName, string Role)
    {
        // 관리자인지 확인하는 속성. Role 값이 "Admin"이면 true.
        // 나중에 관리자만 쓸 수 있는 메뉴를 막을 때 사용.
        public bool IsAdmin => Role == "Admin";
    }
}