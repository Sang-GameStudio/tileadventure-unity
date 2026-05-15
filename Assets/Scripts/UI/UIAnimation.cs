using UnityEngine;
using DG.Tweening; // Sử dụng DOTween

public class UIAnimation : MonoBehaviour
{
    void Start()
    {
        // Hiệu ứng thở: Phóng to 1.1 lần trong 1 giây, lặp lại vô tận (Yoyo) - hiệu ứng cho logo
        transform.DOScale(1.05f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);

        if (gameObject.name == "Hand_Guide")
        {
            // Di chuyển qua lại để chỉ vào nút
            transform.DOMoveX(transform.position.x + 20f, 0.5f).SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void OnDestroy()
    {
        // Khi Object này bị hủy do chuyển cảnh, tự động xóa hiệu ứng gắn liền với nó
        transform.DOKill();
    }
}