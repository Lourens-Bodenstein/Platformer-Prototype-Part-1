using UnityEngine;
using TMPro;

public class Wizard : MonoBehaviour
{
    public GameObject Panel;
    public CollManager Collections;
    public int GoalInv;

    [Header("Panel Text")]
    public TMP_Text panelText;
    public string winText;
    public string loseText;

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (Collections.Collections >= GoalInv)
        {
            panelText.text = winText;
        }
        else
        {
            panelText.text = loseText;
        }
        Panel.SetActive(true);
    }
    public void OnTriggerExit2D(Collider2D collider)
    {
        Panel.SetActive(false);
    }
}
