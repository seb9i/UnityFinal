using UnityEngine;
using TMPro;
using JetBrains.Annotations;
using System.Collections;
using System;
using Random = UnityEngine.Random;

public class RoundManager : MonoBehaviour
{
    public int activePlayer = 1;
    public int Score1;
	public TMP_Text scoreText1;
    public int Score2;
    public bool shootingEnabled = false;
    public GameObject basketball;

    public GameObject rim;
    public Vector2 rimPosition;

    public BallScript basketballScript;

    public TMP_Text scoreText2;
    public TMP_Text playerName1;
    public TMP_Text playerName2;

    public TMP_Text dialogBox;

    public CanvasRenderer dialog;

    public Visuals visuals;

    public int stage = 1;
    public SpriteRenderer[] backgrounds;

    public bool matchOver = false;

    void Start()
    {
        basketballScript = basketball.GetComponent<BallScript>();
        rimPosition = rim.transform.position;
        visuals = visuals.GetComponent<Visuals>();
        showBackground(stage);
        setDialog("");
        disableShooting();
        StartCoroutine(displayTutorial());
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void updateScore(){
        if (matchOver)
        {
            return;
        }
        if (activePlayer == 1)
        {
            Score1 += 1;
		    scoreText1.text = Score1.ToString();
        }
		if (activePlayer == 2)
        {
            Score2 += 1;
		    scoreText2.text = Score2.ToString();
        }


	}

    void setDialog(string text)
    {
        dialogBox.text = text;
        if (text == "")
        {
            dialog.SetAlpha(0f);
        }
        else
        {
            dialog.SetAlpha(1f);
        }
    }

    IEnumerator typingEffect(string Text, float delay)
    {
        for (int i = 0; i <= Text.Length; i++)
        {
            setDialog(Text.Substring(0, i));
            yield return new WaitForSeconds(delay);

        }
        yield return new WaitForSeconds(1);
        setDialog("");
    }

    IEnumerator displayTutorial()
    {
        yield return StartCoroutine(typingEffect("This is a basketball game where you move your mouse and click to shoot at the hoop.", 0.03f));
        yield return StartCoroutine(typingEffect("You alternate turns against the NPC. Win a first to 5 in order to progress. If tied at 5 points, then the game enters a sudden death mode", 0.03f));
        enableShooting();
    }

    int getWinner()
    {
        if (Score1 > 5 && Score2 > 5 && Score2 > Score1)
        {
            return 2;
        }
        if (Score1 > 5 && Score2 > 5 && Score1 > Score2)
        {
            return 1;
        }
        if (Score1 - Score2 >= 2 && Score1 >= 5)
        {
            return 1;
        }
        if (Score2 - Score1 >= 2 && Score2 >= 5)
        {
            return 2;
        }
        return 0;
    }

    public void swapActivePlayer()
    {
        basketballScript.reset_ball();

        int winner = getWinner();
        if (winner != 0)
        {
            StartCoroutine(endMatch(winner));
            return;
        }

        if (activePlayer == 1)
        {
            StartCoroutine(aiShoot(stage));
            activePlayer = 2;
            scoreText1.alpha = 0.3f;
            playerName1.alpha = 0.3f;
            scoreText2.alpha = 1f;
            playerName2.alpha = 1f;


        }
        else if (activePlayer == 2)
        {
            activePlayer = 1;
            scoreText1.alpha = 1f;
            playerName1.alpha = 1f;
            scoreText2.alpha = 0.3f;
            playerName2.alpha = 0.3f;
        }
    }

    IEnumerator endMatch(int winner)
    {
        matchOver = true;
        disableShooting();

        setDialog("Player " + winner + " Wins");
        yield return new WaitForSeconds(3f);

        if (winner == 1 && stage < backgrounds.Length)
        {
            stage += 1;
            showBackground(stage);
        }

        Score1 = 0;
        Score2 = 0;
        scoreText1.text = "0";
        scoreText2.text = "0";
        activePlayer = 1;
        scoreText1.alpha = 1f;
        playerName1.alpha = 1f;
        scoreText2.alpha = 0.5f;
        playerName2.alpha = 0.5f;
        basketballScript.reset_ball();
        setDialog("");
        matchOver = false;
        enableShooting();
    }

    void showBackground(int stageNumber)
    {
        for (int i = 0; i < backgrounds.Length; i++)
        {
            backgrounds[i].sortingOrder = -2;
        }
        backgrounds[stageNumber - 1].sortingOrder = -1;
    }

    public void disableShooting()
    {
        visuals.toggleVisuals(false);
        shootingEnabled = false;

    }
    public void enableShooting()
    {
        if (matchOver)
        {
            return;
        }
        if (activePlayer == 1)
        {
             visuals.toggleVisuals(true);

            shootingEnabled = true;
        }

    }
    public bool canShoot()
    {
        return shootingEnabled;
    }

    IEnumerator aiShoot(int difficulty)
    {
        yield return new WaitForSeconds(1f);
        float randomVariance = Random.Range(2.3f / difficulty, 2.3f / difficulty);
        Vector2 randomRim = new Vector2(Random.Range(rimPosition.x - randomVariance, rimPosition.x + randomVariance), Random.Range(rimPosition.y - randomVariance, rimPosition.y + randomVariance));
        basketballScript.toss_ball_endpoint(randomRim, 75.0f);
        yield return new WaitForSeconds(5f);    
        swapActivePlayer();
        enableShooting();
    }

}