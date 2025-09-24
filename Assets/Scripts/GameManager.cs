using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }

    private static int levelNumber = 1;


    [SerializeField] private List<GameLevel> gameLevelList;
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private int score;
    private float time;
    private bool isTimerActive;
    private void Awake() {
        Instance = this;
    }

    private void Start() {
       Lander.Instance.OnCoinPickup += Lander_OnCoinPickup;
         Lander.Instance.OnLanded += Lander_OnLanded;
        Lander.Instance.OnStateChanged += Lander_OnStateChanged;

        LoadCurrentLevel();
    }

    private void Lander_OnStateChanged(object sender, Lander.OnStateChangedEventArgs e) {
        isTimerActive = e.state == Lander.State.Normal;

        if (e.state == Lander.State.Normal) {
            cinemachineCamera. Target.TrackingTarget = Lander.Instance.transform;
            CinemachineCameraZoom2D.Instance.SetNormalOrthographicSize();

        }
    }

    private void Update() {
        if (!isTimerActive) return;
        time += Time.deltaTime;
    }

    private void LoadCurrentLevel() {
        GameLevel gameLevel = GetGameLevel();
        GameLevel spawnedGameLevel = Instantiate(gameLevel, Vector3.zero, Quaternion.identity);
        Lander.Instance.transform.position = spawnedGameLevel.GetLanderStartPosition();
        cinemachineCamera.Target.TrackingTarget = spawnedGameLevel.GetCameraStartTargetTransform();
        CinemachineCameraZoom2D.Instance.SetTargetOrthographicSize(spawnedGameLevel.GetZoomedOutOrthographicSize());
    }

    private GameLevel GetGameLevel() {
        foreach (GameLevel gameLevel in gameLevelList) {
            if (gameLevel.GetLevelNumber() == levelNumber) {
                return gameLevel;
            }
        }
        return null;
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e) {
       Addscore(e.score);
    }
    private void Lander_OnCoinPickup(object sender, System.EventArgs e) {
       Addscore(500);
    }

    public void Addscore (int addScoreAmount)
    {
        score += addScoreAmount;
        Debug.Log("Score: " + score);

    }

    public int GetScore()
    {
        return score;
    }
    public float GetTime()
    {
        return time;
    }
    public void GoToNextLevel(){
        levelNumber++;
        SceneManager.LoadScene(0);
    }

    public void RetryLevel(){
        SceneManager.LoadScene(0);
    }

    public int GetLevelNumber() { 
       return levelNumber;
    }



}
