using UnityEngine;

public class AirConDoorController : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;

    // Âm thanh máy chạy (Looping Sound)
    // Kéo clip tiếng máy chạy lặp lại vào đây
    public AudioClip runningLoopClip;

    [SerializeField]
    private string boolParameterName = "IsOn";
    private bool isCurrentlyOn = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (animator == null || audioSource == null)
        {
            Debug.LogError("Missing component(s) on Air Conditioner! Check Animator and AudioSource.");
            return;
        }

        // Cấu hình Looping Clip
        audioSource.clip = runningLoopClip;
        audioSource.loop = true;
        animator.SetBool(boolParameterName, isCurrentlyOn);

        // Đảm bảo âm thanh đang TẮT khi bắt đầu trò chơi
        audioSource.Stop();
    }

    public void ToggleDoor()
    {
        if (animator != null && audioSource != null)
        {
            // 1. Đảo ngược trạng thái
            isCurrentlyOn = !isCurrentlyOn;

            // 2. Cập nhật Animation (Mở/Đóng)
            animator.SetBool(boolParameterName, isCurrentlyOn);

            // 3. Điều khiển Âm thanh máy chạy
            if (isCurrentlyOn)
            {
                // Hành động BẬT: Bắt đầu tiếng máy chạy
                audioSource.Play();
            }
            else
            {
                // Hành động TẮT: NGỪNG tiếng máy chạy ngay lập tức
                audioSource.Stop();
            }

            Debug.Log($"Air Conditioner Toggled. State is now: {(isCurrentlyOn ? "BẬT (Running Sound ON)" : "TẮT (Running Sound OFF)")}");
        }
    }
}
