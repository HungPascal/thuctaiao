using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;

public class VRSwitchController : MonoBehaviour
{
    // Cấu trúc để nhóm Light component và Renderer của bóng đèn
    [System.Serializable]
    public class LightControl
    {
        public Light targetLight;
        public MeshRenderer bulbRenderer;
    }

    // 1. Danh sách các đối tượng cần điều khiển (Light + Renderer)
    public List<LightControl> controlledLights;

    // THAY ĐỔI MỚI: Material dùng chung khi đèn BẬT/TẮT
    public Material onMaterial;
    public Material offMaterial;

    // THAY ĐỔI MỚI: Âm thanh khi công tắc được bật/tắt
    public AudioClip switchClickSFX;
    private AudioSource audioSource; // Tham chiếu đến Audio Source

    // 2. Tham chiếu đến thành phần Animator trên công tắc
    private Animator animator;

    // Biến trạng thái
    private bool isLightOn = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        // Lấy thành phần AudioSource trên cùng GameObject
        audioSource = GetComponent<AudioSource>();

        // Kiểm tra lỗi (Quan trọng)
        if (audioSource == null)
        {
            Debug.LogError("AudioSource component missing on the Switch GameObject!");
        }

        // Thiết lập trạng thái ban đầu (TẮT)
        foreach (LightControl control in controlledLights)
        {
            if (control.targetLight != null)
            {
                control.targetLight.enabled = isLightOn;
            }

            // Đặt Material ban đầu (Tắt)
            if (control.bulbRenderer != null && offMaterial != null)
            {
                control.bulbRenderer.material = offMaterial;
            }
        }

        if (animator != null)
        {
            animator.SetBool("IsOn", isLightOn);
        }
    }

    // Hàm này được gọi khi người dùng tương tác
    public void ToggleLightSwitch(SelectEnterEventArgs args)
    {
        // 1. Đảo ngược trạng thái
        isLightOn = !isLightOn;

        Debug.Log("VR Switch Toggled! New state: " + (isLightOn ? "ON" : "OFF"));

        // ******************** THÊM CHỨC NĂNG ÂM THANH ********************
        if (audioSource != null && switchClickSFX != null)
        {
            // Phát âm thanh click ngay khi tương tác
            audioSource.PlayOneShot(switchClickSFX);
        }
        // ******************************************************************

        // 2. Bật/Tắt TẤT CẢ đèn và ĐỔI MATERIAL
        foreach (LightControl control in controlledLights)
        {
            // Bật/Tắt thành phần Light
            if (control.targetLight != null)
            {
                control.targetLight.enabled = isLightOn;
            }

            // Cập nhật Material
            if (control.bulbRenderer != null)
            {
                if (isLightOn)
                {
                    // Đang BẬT: Dùng Material SÁNG
                    if (onMaterial != null)
                    {
                        control.bulbRenderer.material = onMaterial;
                    }
                }
                else
                {
                    // Đang TẮT: Dùng Material TỐI
                    if (offMaterial != null)
                    {
                        control.bulbRenderer.material = offMaterial;
                    }
                }
            }
        }

        // 3. Kích hoạt animation
        if (animator != null)
        {
            animator.SetBool("IsOn", isLightOn);
        }
    }
}