using UnityEngine;
using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using TMPro;
using System.Text.RegularExpressions;


public class LeaderboardManager : MonoBehaviour
{

    [SerializeField] TMP_InputField playerName;
    [SerializeField] GameObject errorMessageContainer;
    [SerializeField] GameObject playerBar;
    [SerializeField] GameObject playerBarParentPrefab;
    Transform playerBarParent;

    async void Start()
    {
        playerBarParent = playerBarParentPrefab.transform;
        await InitializeUnityServices();
    }

    public async void SaveScoreButton()
    {
        string name = playerName.text;
        int score = PlayerPrefs.GetInt("highScore", 0);

        if (!CheckName(name))
            return;

        await SubmitScoreAsync(score, name);

        foreach (Transform chield in playerBarParent)
            Destroy(chield.gameObject);

        await GetTopScoreAsync();
    }

    public void ErrorOkButton()
    {
        errorMessageContainer.SetActive(false);
    }

    bool CheckName(string name)
    {

        if (Regex.IsMatch(name, @"^[a-zA-Z]{3,10}$"))
        {
            return true;
        }
        else
        {
            errorMessageContainer.SetActive(true);
            return false;
        }

    }


    async Task InitializeUnityServices()
    {
        try
        {
            await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            Debug.Log($"Player logged in! Player ID: {AuthenticationService.Instance.PlayerId}");

            await GetTopScoreAsync();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error connecting to Leaderboard service: {e.Message}");
        }
    }

    async Task SubmitScoreAsync(int score, string name)
    {
        try
        {
            await LeaderboardsService.Instance.AddPlayerScoreAsync("Geometric_War", score);
            await AuthenticationService.Instance.UpdatePlayerNameAsync(name);
            Debug.Log($"Score sent successfully! Name: {name} | Score: {score}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"An error occurred while sending the score: {e.Message}");
        }
    }

    async Task GetTopScoreAsync()
    {
        try
        {
            var results = await LeaderboardsService.Instance.GetScoresAsync("Geometric_War", new GetScoresOptions
            {
                Limit = 5
            });

            foreach (var entry in results.Results)
            {
                Debug.Log($"{entry.Rank + 1}. {entry.PlayerName ?? entry.PlayerId} -  {entry.Score}");

                GameObject instance = Instantiate(playerBar, Vector3.zero, Quaternion.identity);
                instance.transform.SetParent(playerBarParent, false);

                TMP_Text number = instance.transform.Find("Number").GetComponent<TMP_Text>();
                TMP_Text name = instance.transform.Find("Name").GetComponent<TMP_Text>();
                TMP_Text score = instance.transform.Find("Score").GetComponent<TMP_Text>();

                number.text = (entry.Rank + 1).ToString() + ".";
                name.text = entry.PlayerName.Split('#')[0];
                score.text = entry.Score.ToString();
            }
        }
        catch(System.Exception e)
        {
            Debug.LogError($"Error while getting scores: {e.Message}");
        }
    }
}
