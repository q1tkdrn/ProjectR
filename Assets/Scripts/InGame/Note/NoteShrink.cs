using UnityEngine;
using UnityEngine.UI;

public class NoteShrink : MonoBehaviour
{
    
    private SpriteRenderer spriteRenderer;
    public float noteSpeed;
    public float minSize;

    public FrameChecker frameChecker;

    void Start()
    {
        noteSpeed = GameObject.Find("RhythmGameController").GetComponent<NoteSync>().noteSpeed;
        minSize = GameObject.Find("RhythmGameController").GetComponent<RhythmGameController>().minSize;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer 컴포넌트를 찾을 수 없습니다.");
        }
    }

    void Update()
    {
        // 현재 크기를 가져옵니다.
        Vector3 currentSize = transform.localScale;
     

        // 크기를 deltaTime과 shrink를 곱해주어 프레임 간의 시간 간격을 고려합니다.
        currentSize -= new Vector3(noteSpeed * Time.deltaTime, noteSpeed * Time.deltaTime, noteSpeed * Time.deltaTime);

        if (currentSize.x <= minSize)
        {
            GameObject.Find("RhythmGameController").GetComponent<NoteManager>().judge(gameObject);
        }

        // 변경된 크기를 스프라이트에 적용합니다.
        transform.localScale = currentSize;
    }
}