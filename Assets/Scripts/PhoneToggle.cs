using UnityEngine;
using System.Collections;

public class PhoneToggle : MonoBehaviour
{
    public GameObject phoneCanvas;
    public KeyCode openKey = KeyCode.P;
    public float animationDuration = 0.3f;
    
    private bool isOpen = false;
    private bool isAnimating = false;
    private RectTransform canvasRect;
    private Vector2 hiddenPosition;
    private Vector2 visiblePosition;

    private void Start()
    {
        if (phoneCanvas != null)
        {
            canvasRect = phoneCanvas.GetComponent<RectTransform>();
            if (canvasRect != null)
            {
                visiblePosition = canvasRect.anchoredPosition;
                hiddenPosition = new Vector2(visiblePosition.x, -Screen.height);
                canvasRect.anchoredPosition = hiddenPosition;
            }
            phoneCanvas.SetActive(true);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(openKey) && !isAnimating)
        {
            isOpen = !isOpen;
            StartCoroutine(AnimatePhone());
        }
    }

    private IEnumerator AnimatePhone()
    {
        if (canvasRect == null) yield break;
        
        isAnimating = true;
        
        Vector2 startPos = canvasRect.anchoredPosition;
        Vector2 targetPos = isOpen ? visiblePosition : hiddenPosition;
        
        float elapsed = 0f;
        
        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            
            canvasRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }
        
        canvasRect.anchoredPosition = targetPos;
        
        UpdateCursorState();
        isAnimating = false;
    }

    private void UpdateCursorState()
    {
        if (isOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && isOpen)
        {
            UpdateCursorState();
        }
    }
}