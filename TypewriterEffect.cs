using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TypewriterEffect : MonoBehaviour
{
    public static TypewriterEffect Instance;
    
    [Header("显示设置")]
    public float charactersPerSecond = 20; // 打字速度
    public float padding = 20f; // 两侧留白
    public float dialogTextPadding = 20f;
    public float maxWidthRatio = 2f / 3f; // 最大宽度比例

    [Header("组件绑定")]
    public TextMeshProUGUI targetShowTextMesh; // 显示文字的组件
    public Image textBackground; // 文字背景
    public RectTransform dialogTextContainer;

    private string fullText;
    private Coroutine typingCoroutine;
    private RectTransform textBackgroundRect;
    private float screenWidth;
    private float screenHeight;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        InitializeComponents();
        GetScreenSize();
    }

    private void InitializeComponents()
    {
        if (targetShowTextMesh == null)
        {
            Debug.LogError("请在Inspector中绑定TextMeshProUGUI");
        }
        
        if (textBackground == null)
        {
            Debug.LogError("请在Inspector中绑定textBackground！");
            return;
        }

        if (dialogTextContainer == null)
        {
            Debug.LogError("请在Inspector中绑定TEXT！");
            return;
        }

        textBackgroundRect = textBackground.rectTransform;
    }

    private void GetScreenSize()
    {
        screenWidth = Screen.width;
        screenHeight = Screen.height;
        Debug.Log($"屏幕分辨率: {screenWidth}x{screenHeight}");
    }

    void Start()
    {
        // StartTyping("你好，我是Miyagi，这是视觉Demo");
    }

    public void StartTyping(string text)
    {
        fullText = text;
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeTextCoroutine());
    }

    private IEnumerator TypeTextCoroutine()
    {
        targetShowTextMesh.text = string.Empty;
        float delay = 1f / charactersPerSecond;

        for (int i = 0; i <= fullText.Length; i++)
        {
            targetShowTextMesh.text = fullText.Substring(0, i);

            float currentTextWidth = targetShowTextMesh.preferredWidth;
            float currentTextHeight = targetShowTextMesh.preferredHeight;

            // 检查是否超出最大宽度
            if (currentTextWidth <= screenWidth * maxWidthRatio)
            {
                // 更新文本位置
                // UpdateTextPosition(currentTextWidth, currentTextHeight);
                UpdateDialogTextContainerPosition();
                UpdateDialogTextContainerPositionFollwRawText(currentTextWidth);
                // 更新文本大小
                UpdateTextSize(currentTextWidth);

            }
            else
            {
                Debug.LogWarning("文本超出最大宽度限制！");
            }

            yield return new WaitForSeconds(delay);
        }
        OnTypingCompleted();
    }

    private void UpdateDialogTextContainerPosition()
    {
        float newX = 0f;
        float newY = -(screenHeight / 2) * maxWidthRatio;
        dialogTextContainer.anchoredPosition = new Vector2(newX, newY);
    }
    private void UpdateDialogTextContainerPositionFollwRawText(float textWidth)
    {
        float finalTextWidth = textWidth + padding + dialogTextPadding;
        dialogTextContainer.sizeDelta = new Vector2(
            finalTextWidth, 
            dialogTextContainer.sizeDelta.y
        );
    }
    private void UpdateTextSize(float textWidth)
    {
        float finalTextWidth = textWidth + padding;
        targetShowTextMesh.rectTransform.sizeDelta = new Vector2(
            finalTextWidth, 
            targetShowTextMesh.rectTransform.sizeDelta.y
        );
    }    

    private void OnTypingCompleted()
    {
        Debug.Log("打字完成");
    }

    private string[] dialogs = {
        "你好呀 " +
        "好的，这是一个简单的2D视觉小说游戏场景的测试文字，包含了基本的叙事、角色对话、旁白和简单的选项分支。你可以直接将其复制到像 Ren‘Py 这样的视觉小说引擎中进行测试。" +
        "authentication features, data synchronization protocols, and the primary dashboard interface.",
        "Hi, 你好呀，MMK",
        "iam a noob dev, it so hard",
        "sorry, my english is not good, hahhhh",
    };

    // private int currentDialogIndex = 0;

    void Update()
    {
        // Debug.Log("Staring");
        // if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        // {
        //     if (currentDialogIndex < dialogs.Length)
        //     {
        //         StartTyping(dialogs[currentDialogIndex]);
        //         currentDialogIndex++;
        //     }
        //     else
        //     {
        //         currentDialogIndex = 0;
        //         Debug.Log("所有对话已播放完毕");
        //     }
        // }
    }
}