using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class AppController : MonoBehaviour
{

    public Button testButton;

    public TextMeshProUGUI testButtonLabel;

    private int num = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        testButton.onClick.AddListener(testButtonFunction);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void testButtonFunction()
    {
        testButtonLabel.SetText($"This is a number = {num}");
        num++;
    }
}
