using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using System;
using System.Threading;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UniTaskPracticeManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Button startButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button resetButton;

    [SerializeField] private Button loadSceneButton;
    [SerializeField] private TextMeshProUGUI loadingSceneText;
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private Slider loadingSlider;

    [SerializeField] private Button section3StartButton;
    [SerializeField] private Button section3CancelButton;
    [SerializeField] private TextMeshProUGUI section3Text;

    [SerializeField] private Slider section3Slider1;
    [SerializeField] private Slider section3Slider2;
    [SerializeField] private Slider section3Slider3;
    [SerializeField] private Slider allSliderProgress;
    private void Start()
    {
        isStarted = false;
        startButton.onClick.AddListener(() => OnStartButtonClicked().Forget());
        pauseButton.onClick.AddListener(() => OnPauseButtonClicked());
        resetButton.onClick.AddListener(() => OnResetButtonClicked());
        resumeButton.onClick.AddListener(() => OnResumeButtonClicked().Forget());

        loadSceneButton.onClick.AddListener(() => OnLoadSceneClicked().Forget());

        section3StartButton.onClick.AddListener(() => OnSection3StartButtonClick().Forget());
        section3CancelButton.onClick.AddListener(() => OnSection3CancelButtonClicked());
    }

    // Section 1
    private string FormatTimeText(float time)
    {
        int min = Mathf.FloorToInt(time / 60);
        int sec = Mathf.FloorToInt(time % 60);
        return $"{min:00}:{sec:00}초";
    }

    private CancellationTokenSource cts;
    private float remainTime = 10f;
    private bool isPause = false;
    private bool isStarted = false;

    private void UpdateTimeText(string msg)
    {
        timeText.text = msg;
    }
    private async UniTask TimeCountDownAsync()
    {
        while (remainTime >= 0)
        {
            try
            {
                //await UniTask.WaitWhile(() => isPause, cancellationToken: cts.Token);
                await UniTask.Delay(1000, cancellationToken: cts.Token);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("취소됨");
                return;
            }
            remainTime -= 1;
            UpdateTimeText($"남은 시간: {FormatTimeText(remainTime)}");
        }
        UpdateTimeText("Time's Up!");
    }

    private async UniTaskVoid OnStartButtonClicked()
    {
        if (!isStarted)
        {
            isStarted = true;
            cts = new CancellationTokenSource();
            remainTime = 10f;
            await TimeCountDownAsync();
        }
    }
    private void OnPauseButtonClicked()
    {
        cts.Cancel();
        cts = new CancellationTokenSource();
        isPause = true;
    }

    private void OnResetButtonClicked()
    {
        cts?.Cancel();
        cts = new CancellationTokenSource();

        isPause = false;
        isStarted = false;
        remainTime = 10f;

        UpdateTimeText($"남은 시간: {FormatTimeText(remainTime)}");
    }
    private async UniTaskVoid OnResumeButtonClicked()
    {
        if (isPause && remainTime > 0)
        {
            isPause = false;
            await TimeCountDownAsync();
        }
    }

    //section 2
    private void SetLoadingSceneText(string msg)
    {
        loadingSceneText.text = msg;
    }
    private async UniTaskVoid OnLoadSceneClicked()
    {
        fadeCanvas.gameObject.SetActive(true);
        await FadeEffect(fadeCanvas, 0f, 1f, 2f);
        
        var asyncOp = SceneManager.LoadSceneAsync("NewScene");
        asyncOp.allowSceneActivation = false;
        float displayProgress = 0f;

        while(!asyncOp.isDone)
        {
            float targetProgress = asyncOp.progress >= 0.9f ? 1f : asyncOp.progress;

            displayProgress = Mathf.MoveTowards(displayProgress, targetProgress, Time.deltaTime * 2f);
            SetLoadingSlider(displayProgress);
            SetLoadingSceneText($"Loading... {displayProgress * 100 : 00}%");
            await UniTask.Yield();
            if (asyncOp.progress >= 0.9f && Mathf.Approximately(displayProgress, 1f))
            {
                break;
            }
        }

        await FadeEffect(fadeCanvas, 1f, 0f, 2f);
        asyncOp.allowSceneActivation = true;
        fadeCanvas.gameObject.SetActive(false);
    }
    private void SetLoadingSlider(float progress)
    {
        loadingSlider.value = progress;
    }


    private async UniTask FadeEffect(CanvasGroup canvasGroup, float from, float to, float duration)
    {
        canvasGroup.alpha = from;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            canvasGroup.alpha = Mathf.Lerp(from, to, t);
            await UniTask.Yield();
        }
        canvasGroup.alpha = to;
    }


    //section 3
    private void SetSection3Text(string msg)
    {
        section3Text.text = msg;
    }

    private void ResetProgressBar()
    {
        section3Slider1.value = 0f;
        section3Slider2.value = 0f;
        section3Slider3.value = 0f;
    }

    private async UniTask LoadAsync(Slider progressBar, int ms)
    {
        if (progressBar == null)
        {
            Debug.LogError("progressBar가 null입니다! 인스펙터에서 할당을 확인하세요.");
            return;
        }
        int steps = 30;
        int delayPerSteps = ms / steps;

        for(int i = 0; i <= steps; i++)
        {
            progressBar.value = (float) i / steps;
            UpdateAllSliderPrgress();
            await UniTask.Delay(delayPerSteps, cancellationToken:cts.Token);
        }
    }

    private void UpdateAllSliderPrgress()
    {
        float total = section3Slider1.value + section3Slider2.value + section3Slider3.value;
        allSliderProgress.value = total / 3f;
    }

    private async UniTaskVoid OnSection3StartButtonClick()
    {
        ResetProgressBar();

        cts?.Cancel();
        cts?.Dispose();
        cts = new CancellationTokenSource();         

        DateTime startTime = DateTime.Now;

        var loadingTasks = UniTask.WhenAll(
            LoadAsync(section3Slider1, 5000),            
            LoadAsync(section3Slider2, 3000),
            LoadAsync(section3Slider3, 7000)
            );

        var timeOutTask = UniTask.Delay(TimeSpan.FromSeconds(10), cancellationToken: cts.Token);

        var completed = await UniTask.WhenAny( loadingTasks, timeOutTask );
        
        if(completed == 1)
        {
            OnSection3CancelButtonClicked();
            SetSection3Text("Loading timeout!");
        }
        else
        {
            SetSection3Text("All resources loaded!");
        }
    }

    private void OnSection3CancelButtonClicked()
    {
        cts?.Cancel();
        cts?.Dispose();
        SetSection3Text("Loading cancelled");
        cts = new CancellationTokenSource();
    }

    private async UniTaskVoid LoadResources()
    {
        Debug.Log("LoadResources");
        var cubeResource = await Resources.LoadAsync<GameObject>("RotatingCube").ToUniTask() as GameObject;
        Instantiate(cubeResource);
        Debug.Log("리소스 로드 완료");
    }
}
