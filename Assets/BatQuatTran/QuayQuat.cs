using UnityEngine;

public class FanController : MonoBehaviour
{
    [Header("Cài đặt Quạt")]
    public float tocDoQuay = 500f;
    public bool dangQuay = false;

    // Thêm dòng này để chọn trục xoay ngay bên ngoài
    [Tooltip("Đặt 1 vào trục bạn muốn xoay. Ví dụ X=0, Y=1, Z=0")]
    public Vector3 huongXoay = new Vector3(0, 0, 1);

    public void BatTatQuat()
    {
        dangQuay = !dangQuay;
    }

    void Update()
    {
        if (dangQuay)
        {
            // Thay Vector3.up bằng biến huongXoay
            transform.Rotate(huongXoay * tocDoQuay * Time.deltaTime);
        }
    }
}