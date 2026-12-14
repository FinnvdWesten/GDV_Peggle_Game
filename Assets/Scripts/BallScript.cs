using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.VisualScripting;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    public int comboTimer = 0;
    public GameObject comboUI;
    public GameObject scoreUI;
    public TextMeshProUGUI ComboText;
    public TextMeshProUGUI ComboValueText;
    public TextMeshProUGUI ScoreText;
    private Rigidbody2D rigidbody2D;
    public int comboValue;
    public int comboResetTime = 150;
    public int peggleScore = 100;
    public GameObject spawnPoint;
    public float speed = 1f;
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        ScoreText.text = ScoreManager.Instance.score.ToString();
    }

    void Update()
    {
        //Combo timer
        comboTimer += 1;
        if (comboTimer > comboResetTime)
        {
            comboUI.SetActive(false);
            comboValue = 1;
        }


        //Spawn coin at coin spawnpoint
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            transform.position = spawnPoint.transform.position;
        }

        if(comboValue < 6)
        {
            ComboText.color = Color.white;
            ComboValueText.color = Color.white;
        }

        if (comboValue >= 6)
        {
            float hue = Mathf.Repeat(Time.time * speed, 1f);
            ComboText.color = Color.HSVToRGB(hue, 1f, 1f);
            ComboValueText.color = Color.HSVToRGB(hue, 1f, 1f);
        }
    }


    void OnCollisionEnter2D(Collision2D collision) {

        //For the combo
        if (collision.gameObject.tag == "Peggle")
        {
            if(comboValue == 0)
            {
                ComboText.color = Color.white;
                comboValue = 1;
            }
            if(comboValue == 1)
            {
                ScoreManager.Instance.AddScore(peggleScore);
                ScoreText.text = ScoreManager.Instance.score.ToString();
            }
            else if (comboValue > 1)
            {
                ScoreManager.Instance.AddScore(peggleScore * comboValue);
                ScoreText.text = ScoreManager.Instance.score.ToString();

                //Turning on combo UI
                comboUI.SetActive(true);
                ComboText.text = comboValue.ToString();
            }
            comboValue += 1;
            comboTimer = 0;

        }
    }
    
    
}
