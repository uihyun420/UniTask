using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Rendering.Universal;
using Cysharp.Threading.Tasks.CompilerServices;

public class UniTaskManager : MonoBehaviour
{
    public Button delayButton;
    public Button delayFrameButton;
    public Button yieldButton;
    public Button nextFrameButton;
    public TextMeshProUGUI[] sectionTexts;

    public Button sequentialButton;
    public Button whenAllButton;
    public Button whenAnyButton;

    public Slider progressBar1;
    public Slider progressBar2;
    public Slider progressBar3;

    public Button loadResourceButton;
    public Button loadingWithProgressBarButton;
    public Button cancelButton;

    public Slider loadingProgressBar;

    public Button updateButton;
    public Button fixedUpdateButton;
    public Button lateUpdateButton;

    public Button destroyTokenButton;
    public Button timeOutTokenButton;
    public Button linkedTokenButton;
    public Button cancelSection5Button;
    public Slider section5ProgressBar;

    public Button fadeInButton;
    public Button fadeOutButton;
    public Button animationButton;
    public Button waitForInputButton;
    public CanvasGroup fadePanel;
    public Transform animatedCube;
    
    private CancellationTokenSource section5Cts;


    private void Start()
    {
        ResetProgressBar();
        delayButton.onClick.AddListener(() => OnDelayClicked().Forget());
        delayFrameButton.onClick.AddListener(() => OnDelayFrameClicked().Forget());
        yieldButton.onClick.AddListener(() => OnYieldClicked().Forget());
        nextFrameButton.onClick.AddListener(() => OnNextFrameClicked().Forget());

        sequentialButton.onClick.AddListener(() => OnSequencialClicked().Forget());
        whenAllButton.onClick.AddListener(() => OnWhenAllClicked().Forget());
        whenAnyButton.onClick.AddListener(() => OnWhenAnyClicked().Forget());

        loadResourceButton.onClick.AddListener(() => OnResourceClicked().Forget());
        loadingWithProgressBarButton.onClick.AddListener(() => OnLoadWithProgressBarClicked().Forget());
        cancelButton.onClick.AddListener(() => OnCancleClicked());

        updateButton.onClick.AddListener(() => OnUpdateClicked().Forget());
        fixedUpdateButton.onClick.AddListener(() => OnFixedUpdateClicked().Forget());
        lateUpdateButton.onClick.AddListener(() => OnLateUpdateClicked().Forget());

        destroyTokenButton.onClick.AddListener(() => OnDestroyTokenClicked().Forget());
        timeOutTokenButton.onClick.AddListener(() => OnTimeOutClicked().Forget());
        linkedTokenButton.onClick.AddListener(() => OnClickLinkedCtsClicked().Forget());
        cancelSection5Button.onClick.AddListener(() => OnCancelSection5Clicked());

        fadeInButton.onClick.AddListener(() => OnFadeInClicked().Forget());
        fadeOutButton.onClick.AddListener(() => OnFadeOutClicked().Forget());
        animationButton.onClick.AddListener(() => OnAnimationClicked().Forget());
        waitForInputButton.onClick.AddListener(() => OnWaitKeyClicked().Forget());
    }
    private void UpdateSectionText(int section, string msg)
    {
        var log = $"[Section {section - 1}] {msg}";
        sectionTexts[section - 1].text = log;
        Debug.Log(log);
    }
    private async UniTaskVoid  OnDelayClicked()
    {
        UpdateSectionText(1, "OnDelayClicked()");

        await UniTask.Delay(1000);

        UpdateSectionText(1, "2초 대기 완료");
    }
    private async UniTaskVoid OnDelayFrameClicked()
    {
        UpdateSectionText(1, "OnDelayFrameClicked()");
        int startFrame = Time.frameCount;
        await UniTask.DelayFrame(60);
        int endFrame = Time.frameCount;

        UpdateSectionText(1, $"{endFrame - startFrame}");
    }
    private async UniTaskVoid OnYieldClicked()
    {
        UpdateSectionText(1, "OnYieldClicked()");
        int startFrame = Time.frameCount;

        await UniTask.Yield();
        int endFrame = Time.frameCount;

        UpdateSectionText(1, $"Yield 완료 : 시작({startFrame}) 끝({endFrame})");
    }

    private async UniTaskVoid OnNextFrameClicked()
    {
        UpdateSectionText(1, "OnYieldClicked()");
        int startFrame = Time.frameCount;
        await UniTask.NextFrame();
        int endFrame = Time.frameCount;
        UpdateSectionText(1, $"Yield 완료 : 시작({startFrame}) 끝({endFrame})");
    }

    //Section 2 
    private void ResetProgressBar()
    {
        progressBar1.value = 0;
        progressBar2.value = 0;
        progressBar3.value = 0;
    }
    private async UniTask FakeLoadAsync(Slider progressBar, int ms)
    {
        int steps = 20;
        int delayPerStep = ms / steps; 
        
        for(int i = 0; i <= steps; i++)
        {
            progressBar.value = (float)i / steps;
            await UniTask.Delay(delayPerStep);
        }
    }

    private async UniTaskVoid OnSequencialClicked()
    {
        ResetProgressBar();
        UpdateSectionText(2, "OnSequencialClicked");

        float startTime = Time.time;

        await FakeLoadAsync(progressBar1, 2000);
        await FakeLoadAsync(progressBar2, 2500);
        await FakeLoadAsync(progressBar3, 1500);

        float elapsed = Time.time - startTime;
        UpdateSectionText(2, $"순차 실행 완료: {elapsed} 초");
    }
    private async UniTaskVoid OnWhenAllClicked()
    {
        ResetProgressBar();
        UpdateSectionText(2, "OnSequencialClicked");

        float startTime = Time.time;

        await UniTask.WhenAll(
         FakeLoadAsync(progressBar1, 2000),
         FakeLoadAsync(progressBar2, 2500),
         FakeLoadAsync(progressBar3, 1500));

        float elapsed = Time.time - startTime;
        UpdateSectionText(2, $"WhenAll 실행 완료: {elapsed} 초");
    }
    private async UniTaskVoid OnWhenAnyClicked()
    {
        ResetProgressBar();
        UpdateSectionText(2, "OnSequencialClicked");

        float startTime = Time.time;

       int index = await UniTask.WhenAny(
         FakeLoadAsync(progressBar1, 2000),
         FakeLoadAsync(progressBar2, 2500),
         FakeLoadAsync(progressBar3, 1500));

        float elapsed = Time.time - startTime;
        UpdateSectionText(2, $"WhenAny 실행 완료: {elapsed} 초");
    }

    //Section 3
    private void OnDestroy()
    {
        loadCts?.Cancel();
        loadCts?.Dispose();
    }
    private CancellationTokenSource loadCts;
    private async UniTaskVoid OnResourceClicked()
    {
        UpdateSectionText(3, "OnResourceClicked");

        var prefab =  await Resources.LoadAsync<GameObject>("RotatingCube").ToUniTask() as GameObject;
        UpdateSectionText(3, "리소스 로딩 완료");
        Instantiate(prefab);       
    }
    private async UniTaskVoid OnLoadWithProgressBarClicked()
    {
        loadCts?.Cancel();
        loadCts?.Dispose();
        loadCts = new CancellationTokenSource();

        try
        {
            UpdateSectionText(3,"로딩 시작");
            loadingProgressBar.value = 0;

            for(int i = 0; i < 100; i++)
            {
                loadCts.Token.ThrowIfCancellationRequested();
                loadingProgressBar.value = i / 100f;
                UpdateSectionText(3, $"로딩: {i}%");
                await UniTask.Delay(50, cancellationToken: loadCts.Token);
            }
        }
        catch(OperationCanceledException)
        {
            UpdateSectionText(3, "로딩 취소");
        }
    }
    private void OnCancleClicked()
    {
        if(loadCts != null && !loadCts.IsCancellationRequested)
        {
            loadCts?.Cancel();
            loadCts?.Dispose();
            loadCts = null;
        }
        else
        {
            UpdateSectionText(3, "실패");
        }
    }

    //Section 4
    private async UniTaskVoid OnUpdateClicked()
    {
        UpdateSectionText(4, "OnUpdateClicked");
        for(int i = 0; i < 3; i++)
        {
            await UniTask.Yield(PlayerLoopTiming.Update);
            UpdateSectionText(4, $"업데이트 프레임 {Time.frameCount}");

        }

        UpdateSectionText(4, "업데이트 타이밍 테스트 끝");
    }
    private async UniTaskVoid OnFixedUpdateClicked()
    {
        UpdateSectionText(4, "OnFixedUpdateClicked");
        for (int i = 0; i < 3; i++)
        {
            await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
            UpdateSectionText(4, $"픽스드 업데이트 프레임 {Time.time}");
        }

        UpdateSectionText(4, "픽스드 업데이트 타이밍 테스트 끝");
    }
    private async UniTaskVoid OnLateUpdateClicked()
    {
        UpdateSectionText(4, "OnLateUpdateClicked");
        for (int i = 0; i < 3; i++)
        {
            await UniTask.Yield(PlayerLoopTiming.LastTimeUpdate);
            UpdateSectionText(4, $"레이트 업데이트 프레임 {Time.frameCount}");
        }

        UpdateSectionText(4, "레이트 업데이트 타이밍 테스트 끝");
    }


    //Section 5
    public async UniTask LongTaskAsync(CancellationToken ct)
    {
        UpdateSectionText(5, "Long task started... (10s)");
        section5ProgressBar.value = 0;

        for (int i = 0; i <= 100; i++)
        {
            ct.ThrowIfCancellationRequested();
            section5ProgressBar.value = i / 100f;

            UpdateSectionText(5, $"Progress: {i}% (Cancellable)");

            await UniTask.Delay(100, cancellationToken: ct);
        }

        UpdateSectionText(5, "Task complete! (100%)");
    }

    private async UniTaskVoid OnDestroyTokenClicked()
    {
        UpdateSectionText(5, "OnDestroyTokenClicked");
        try
        {
            await LongTaskAsync(this.GetCancellationTokenOnDestroy());
            UpdateSectionText(5, "테스크 완료");
        }
        catch (OperationCanceledException)
        {
            UpdateSectionText(5, "취소");
        }
    }

    private async UniTaskVoid OnTimeOutClicked()
    {
        UpdateSectionText(5, "OnTimeOutClicked");

        var cts = new CancellationTokenSource();
        cts.CancelAfterSlim(TimeSpan.FromSeconds(3));

        try
        {
            await LongTaskAsync(cts.Token);
            UpdateSectionText(5, "테스크 완료");

        }
        catch (OperationCanceledException)
        {
            UpdateSectionText(5, "타임 아웃 취소");
        }
    }

    private async UniTaskVoid OnClickLinkedCtsClicked()
    {
        UpdateSectionText(5, "OnClickLinkedCtsClicked");

        section5Cts?.Cancel();
        section5Cts?.Dispose();
        section5Cts = new CancellationTokenSource();

        var timeOutCts = new CancellationTokenSource();
        timeOutCts.CancelAfterSlim(TimeSpan.FromSeconds(3));

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            section5Cts.Token,
            timeOutCts.Token,
            this.GetCancellationTokenOnDestroy()
        );
        try
        {
            await LongTaskAsync(linkedCts.Token);
        }
        catch (OperationCanceledException)
        {
            if(timeOutCts.IsCancellationRequested)
            {
                UpdateSectionText(5, "타임아웃 취소");
            }
            else if (section5Cts.IsCancellationRequested)
            {
                UpdateSectionText(5, "수동 취소");
            }
            else
            {
                UpdateSectionText(5, "OnDestroy 취소");
            }
        }
        finally
        {
            timeOutCts.Dispose();
            linkedCts.Dispose();

            section5Cts.Dispose();
            section5Cts = null;
        }
    }

    private void OnCancelSection5Clicked()
    {
        if (section5Cts != null)
        {
            try
            {
                if (!section5Cts.IsCancellationRequested)
                {
                    section5Cts.Cancel();
                }
            }
            catch (ObjectDisposedException)
            {
                UpdateSectionText(5, "이미 해제된 토큰입니다.");
            }
        }
        else
        {
            UpdateSectionText(5, "테스크 없음");
        }
    }



    //Section 6
    private async UniTask FadeAsync(CanvasGroup canvasGroup, float from, float to, float duration)
    {
        canvasGroup.alpha = from;
        float elapsed = 0f;
        while(elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            canvasGroup.alpha = Mathf.Lerp(from, to, t);
            await UniTask.Yield();
        }
        canvasGroup.alpha = to;
    }

    private async UniTask MoveToAsync(RectTransform target, Vector2 to, float duration)
    {
        Vector2 from = target.anchoredPosition;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            target.anchoredPosition = Vector2.Lerp(from, to, t);
            await UniTask.Yield();
        }
        target.anchoredPosition = to;
    }

    private async UniTask RotateToAsync(Transform target, float speed, float duration)
    {
        float from = target.eulerAngles.z;
        float elapsed = 0f;
        float currentAngle = from;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;            
            currentAngle += speed * Time.deltaTime;
            target.rotation = Quaternion.Euler(0f, 0f, currentAngle);
            await UniTask.Yield();
        }
        target.rotation = Quaternion.Euler(0f, 0f, from + speed * duration);
    }

    private async UniTask OnFadeInClicked()
    {
        UpdateSectionText(6, "OnFadeInClicked");
        await FadeAsync(fadePanel, 0f, 1f, 0.5f);
        UpdateSectionText(6, "페이드 인 완료");
    }
    private async UniTask OnFadeOutClicked()
    {
        UpdateSectionText(6, "OnFadeOutClicked");
        await FadeAsync(fadePanel, 1f, 0f, 0.5f);
        UpdateSectionText(6, "페이드 아웃 완료");
    }

    private async UniTaskVoid OnAnimationClicked()
    {
        UpdateSectionText(6, "OnAnimationClicked");
        var rectTr = animatedCube as RectTransform;
        var originalPos = rectTr.anchoredPosition;

        await MoveToAsync(rectTr, originalPos + Vector2.up * 50f, 0.5f);
        UpdateSectionText(6, "1. 위로 이동 완료");

        await RotateToAsync(animatedCube, 360f, 0.5f);
        UpdateSectionText(6, "2. 회전 완료");

        await MoveToAsync(rectTr, originalPos, 0.5f);
        UpdateSectionText(6, "3. 원위치 완료");
    }

    private async UniTaskVoid OnWaitKeyClicked()
    {
        UpdateSectionText(6, "OnWaitKeyClicked");
        await UniTask.WaitUntil(() => Input.anyKey);
        UpdateSectionText(6, "키 입력");
    }
}
