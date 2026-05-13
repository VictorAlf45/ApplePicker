/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UI; // This line enables use of uGUI classes like Text. // a
using TMPro;

public class ScoreCounter : MonoBehaviour {
     [Header("Dynamic")]
// b
public int score = 0;

//private Text uiText; 
private TextMeshProGUI uiText;
// c

void Start() {
 uiText = GetComponent<TextMeshProUGUI>();
// d
}

void Update() {
uiText.text = score.ToString( "#,0" ); // This 0 is a zero! // e
 }
 }

 */

 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    [Header("Dynamic")]
    public int score = 0;

    private TextMeshProUGUI uiText;

    void Start()
    {
        uiText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        uiText.text = score.ToString("#,0");
    }
}