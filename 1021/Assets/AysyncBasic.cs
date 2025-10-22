using System;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class AysyncBasic : MonoBehaviour
{
    public TextMeshProUGUI section1StatusText;
    public TextMeshProUGUI section2StatusText;


    public Slider progressBar1;
    public Slider progressBar2;
    public Slider progressBar3;
    public TextMeshProUGUI section3StatusText;


    public Slider timeOutSlider;
    public TextMeshProUGUI section4StatusText;
    public TextMeshProUGUI timeOutValue;


    public TextMeshProUGUI section5StatusText;
    public Transform cubeObjTr;

    private void Start()
    {
        InitTimeOutSlider();
    }
    private void OnDestroy()
    {
        delayCts?.Cancel();
        delayCts?.Dispose();
    }
    public void OnSyncDownloadButtonClicked()
    {
        UpdateSection1Text("OnSyncDownloadButtonClicked: Start");

        Thread.Sleep(3000);

        UpdateSection1Text("OnSyncDownloadButtonClicked: End");
    }
    public async void OnAsyncDownloadButtonClicked() 
    {
        UpdateSection1Text("OnAsyncDownloadButtonClicked: Start");

        await Task.Delay(3000);

        UpdateSection1Text("OnAsyncDownloadButtonClicked: End");
    }

    private void UpdateSection1Text(string msg)
    {
        section1StatusText.text = msg;
        Debug.Log($"[Section1]{msg}");
    }

    // Section 2
    private CancellationTokenSource delayCts = new CancellationTokenSource();

    public async void OnDelayClicked(int seconds)
    {
        UpdateSection2Text($"대기중: {seconds} 초...");

        for(int i = seconds; i > 0; i--)
        {
            UpdateSection2Text($"남은 시간 : {i} 초...");
            await Task.Delay(1000);
        }
        UpdateSection2Text($"대기 완료");
    }

    public async void OnCancelableDelayClicked()
    {
        delayCts?.Cancel();
        delayCts?.Dispose();
        delayCts = new CancellationTokenSource();

        try
        {       
            for (int i = 10; i > 0; i--)
            {
                delayCts.Token.ThrowIfCancellationRequested();
                UpdateSection2Text($"남은 시간 : {i} 초...");
                await Task.Delay(1000, delayCts.Token);
            }
            UpdateSection2Text($"10초 대기 완료");
        }
        catch(OperationCanceledException)
        {
            UpdateSection2Text("10초 대기 취소");
        }        
    }
    public void OnCancelDelayClicked()
    {
        delayCts?.Cancel();
        delayCts?.Dispose();
        delayCts = new CancellationTokenSource();
    }

    private void UpdateSection2Text(string msg)
    {
        section2StatusText.text = msg;
        Debug.Log($"[Section2]{msg}");
    }


    // Section 3

    private void ResetProgressBars()
    {
        progressBar1.value = 0;
        progressBar2.value = 0;
        progressBar3.value = 0;
    }

    public async void OnSequencialDownloadClicked()
    {
        ResetProgressBars();
        UpdateSection3Text("순차 다운로드 시작");

        float startTime = Time.time;

        await FakeDownloadAsync(progressBar1, 1, 2000);
        progressBar1.value = 1;
        await FakeDownloadAsync(progressBar2, 2, 2000);
        progressBar2.value = 1;
        await FakeDownloadAsync(progressBar3, 3, 2000);
        progressBar3.value = 1;

        float elapsed = Time.time - startTime;  // 지나간 시간

        UpdateSection3Text($"순차 다운로드 끝: {elapsed} 초");
    }
    public async void OnParalleDownloadClicked()
    {
        ResetProgressBars();
        UpdateSection3Text("병렬 다운로드 시작");

        float startTime = Time.time;

        Task task1 = FakeDownloadAsync(progressBar1, 1, 2000);
        Task task2 = FakeDownloadAsync(progressBar2, 2, 2000);
        Task task3 = FakeDownloadAsync(progressBar3, 3, 2000);

        await Task.WhenAll(task1, task2, task3); // 병렬일때는 WhenAll

        float elapsed = Time.time - startTime;  // 지나간 시간

        progressBar1.value = 1;
        progressBar2.value = 1;
        progressBar3.value = 1;
        UpdateSection3Text($"병렬 다운로드 끝: {elapsed} 초");
    }

    private async Task FakeDownloadAsync(Slider progressbar, int index, int durationMs)
    {
        int steps = 20;
        int delayPerStep = durationMs / steps;
        for(int i = 0; i < steps; i++)
        {
            progressbar.value = (float)i / steps;
            await Task.Delay(delayPerStep);
        }

        Debug.Log($"[Section3] 파일 {index} 다운로드 완료");
    }
    private void UpdateSection3Text(string msg)
    {
        section3StatusText.text = msg;
        Debug.Log($"[Section3 {msg}]");
    }

    // Section 4
    private void InitTimeOutSlider()
    {
        timeOutSlider.minValue = 1f;
        timeOutSlider.maxValue = 5f;
        timeOutSlider.value = 3f;
        OnTimeOutSliderChanged(timeOutSlider.value);
        timeOutSlider.onValueChanged.AddListener(OnTimeOutSliderChanged);
    }
    private void OnTimeOutSliderChanged(float value)
    {
        timeOutValue.text = $"{value} 초";
    }

    private void UpdateSection4Text(string msg)
    {
        section4StatusText.text = msg;
        Debug.Log($"[Section4 {msg}]");
    }

    public async void OnTimeOutDownloadClicked()
    {
        UpdateSection4Text("다운로드 시작");

        Task downloadTask = Task.Delay(4000);
        Task timeOutTask = Task.Delay((int)timeOutSlider.value * 1000);

        Task completedTask = await Task.WhenAny(downloadTask, timeOutTask);
        if(completedTask == downloadTask)
        {
            UpdateSection4Text("다운로드 완료");
        }
        else
        {
            UpdateSection4Text("타임 아웃");
        }
    }

    // Section 5
    private void UpdateSection5Text(string msg)
    {
        section5StatusText.text = msg;
        Debug.Log($"[Section5 {msg}]");
    }

    public async void OnSafeCodeClicked()
    {
        UpdateSection5Text("OnSafeCodeClicked");
        await Task.Delay(1000);
        cubeObjTr.position += Vector3.up * 0.5f;
        UpdateSection5Text("큐브 이동 완료");

    }
    public async void OnUnSafeCodeClicked()
    {
        UpdateSection5Text("OnUnSafeCodeClicked");

        await Task.Run(() =>
        {
            Thread.Sleep(1000);
            cubeObjTr.position += Vector3.up * 0.5f;
        }
        );
    }


    // Section 6
    // startTask 누르면 슬라이더 차는것 cancle누르면 멈춤 다시 starttask 누르면 초기화 후 다시 큐브가 없어지면 또 정지

    public Slider cancellationSlider;
    public TextMeshProUGUI section6StatusText;
    

    private async Task CancelFakeDownloadAsync(Slider progressbar, int durationMs)
    {
        int steps = 20;
        int delayPerStep = durationMs / steps;

        for (int i = 0; i < steps; i++)
        {
            delayCts.Token.ThrowIfCancellationRequested();
            progressbar.value = (float)i / steps;
            await Task.Delay(delayPerStep, delayCts.Token);
        }
        cancellationSlider.value = 1;        
    }

    private void UpdateSection6Text(string msg)
    {
        section6StatusText.text = msg;
        Debug.Log($"[Section6 {msg}]");
    }

    public  void OnCancelClicked()
    {
        delayCts?.Cancel();
        delayCts?.Dispose();
        delayCts = new CancellationTokenSource();
    }

    private void ResetCancellationBars()
    {
        cancellationSlider.value = 0;
    }

    public async void OnStartTaskClicked()
    {
        ResetCancellationBars();
        UpdateSection6Text("다운로드 시작");

        float startTime = Time.time;
        try
        {
            await CancelFakeDownloadAsync(cancellationSlider, 2000);

        }
        catch(OperationCanceledException)
        {
            Debug.Log("취소됨");
        }       

        float elapsed = Time.time - startTime;  // 지나간 시간        

        UpdateSection6Text($"다운로드 끝: {elapsed} 초");
    }
}
