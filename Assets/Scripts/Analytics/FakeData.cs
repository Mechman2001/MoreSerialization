using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UnityConsent;

public class FakeData : MonoBehaviour
{
    private int lives;
    private int deaths;
    private int level;
    private bool hasWon;
    private int coins;
    private float elapsedTime;


    async void Awake()
    {
        await UnityServices.InitializeAsync();
        //AnalyticsService.Instance.StartDataCollection();

        EndUserConsent.SetConsentState(new ConsentState
        {
            AnalyticsIntent = ConsentStatus.Granted
        });


        lives = 3;
        level = 1;
        hasWon = false;
        coins = 100;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
    }

    public void LevelUp()
    {
        Debug.Log("You got more passionate");
        level++;
    }

    public void Die()
    {
        deaths++;
        Debug.Log($"You've died {deaths} times dumbass");
        CustomEvent died = new CustomEvent("Died")
        {
            {"time_elapsed", elapsedTime },
            {"total_deaths", deaths }
        };

        AnalyticsService.Instance.RecordEvent("Died");
    }

    public void CompleteLevel()
    {
        Debug.Log("You did it, yay");
        hasWon = true;
    }
}
