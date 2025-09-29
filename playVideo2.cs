using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using System.IO;
using System.Text.RegularExpressions;

public class playVideo2 : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject isShowDialogContriner;
    private TypewriterEffect tyE;
    
    private bool isVideoPlaying = false;
    private int currentSubtitleIndex = -1;
    private List<SubtitleData> subtitles = new List<SubtitleData>();

    // 字幕数据结构
    [System.Serializable]
    public class SubtitleData
    {
        public float start;
        public float end;
        public string text;

        public SubtitleData(float start, float end, string text)
        {
            this.start = start;
            this.end = end;
            this.text = text;
        }
    }

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = FindObjectOfType<VideoPlayer>();

        if (tyE == null)
            tyE = FindObjectOfType<TypewriterEffect>();

        // 加载字幕文件
        LoadSubtitles("subtitles.txt");
        
        Debug.Log("开始隐藏对话");
        HideSubtitle();
    }

    void Update()
    {
        isPlayVideo();
        
        if (isVideoPlaying)
        {
            CheckVideoTime();
        }
    }

    // 加载字幕文件
    void LoadSubtitles(string fileName)
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        
        if (!File.Exists(path))
        {
            Debug.LogError($"字幕文件不存在: {path}");
            return;
        }

        try
        {
            string content = File.ReadAllText(path);
            ParseSubtitles(content);
            Debug.Log($"成功加载 {subtitles.Count} 条字幕");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"加载字幕失败: {e.Message}");
        }
    }

    // 解析字幕内容
    void ParseSubtitles(string content)
    {
        subtitles.Clear();
        
        foreach (string line in content.Split('\n'))
        {
            string trimmedLine = line.Trim();
            if (string.IsNullOrEmpty(trimmedLine)) continue;

            // 匹配格式: 00:01:34 00:03:49 字幕内容
            var match = Regex.Match(trimmedLine, @"(\d{2}):(\d{2}):(\d{2})\s+(\d{2}):(\d{2}):(\d{2})\s+(.+)");
            
            if (match.Success)
            {
                if (TryParseTime(match, 1, out float start) && TryParseTime(match, 4, out float end))
                {
                    string text = match.Groups[7].Value.Trim();
                    subtitles.Add(new SubtitleData(start, end, text));
                }
            }
        }
    }

    // 解析时间
    bool TryParseTime(Match match, int group, out float time)
    {
        time = 0;
        if (!int.TryParse(match.Groups[group].Value, out int min) || 
            !int.TryParse(match.Groups[group+1].Value, out int sec) || 
            !int.TryParse(match.Groups[group+2].Value, out int ms)) 
            return false;

        if (sec >= 60 || ms >= 100) return false;

        time = min * 60 + sec + ms / 100f;
        return true;
    }

    void CheckVideoTime()
    {
        if (subtitles.Count == 0) return;
        
        float currentTime = (float)videoPlayer.time;
        int targetSubtitleIndex = -1;
        string targetSubtitleText = "";
        
        // 查找当前时间对应的字幕
        for (int i = 0; i < subtitles.Count; i++)
        {
            var subtitle = subtitles[i];
            if (currentTime >= subtitle.start && currentTime <= subtitle.end)
            {
                targetSubtitleIndex = i;
                targetSubtitleText = subtitle.text;
                break;
            }
        }
        
        // 只有当字幕段发生变化时才执行操作
        if (targetSubtitleIndex != currentSubtitleIndex)
        {
            currentSubtitleIndex = targetSubtitleIndex;
            
            if (currentSubtitleIndex >= 0)
            {
                ShowSubtitle();
                tyE.StartTyping(targetSubtitleText);
                Debug.Log($"显示字幕: {targetSubtitleText}");
            }
            else
            {
                HideSubtitle();
                Debug.Log("隐藏字幕");
            }
        }
    }

    void ShowSubtitle()
    {
        if (isShowDialogContriner != null)
            isShowDialogContriner.SetActive(true);
    }
    
    void HideSubtitle()
    {
        if (isShowDialogContriner != null)
            isShowDialogContriner.SetActive(false);
    }
    
    void isPlayVideo()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && !isVideoPlaying)
        {
            videoPlayer.Play();
            isVideoPlaying = true;
            Debug.Log("开始播放视频");
        }
    }

    // 调试用：在Inspector中显示当前加载的字幕
    [ContextMenu("打印所有字幕")]
    void PrintAllSubtitles()
    {
        foreach (var sub in subtitles)
        {
            Debug.Log($"{sub.start:F2}s - {sub.end:F2}s: {sub.text}");
        }
    }
}