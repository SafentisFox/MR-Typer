using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TextTyping : MonoBehaviour
{


    [System.Serializable]
    public class Text
    {
        public int id;
        public string title;
        public string body;
    }

    public class TextList
    {
        public Text[] texts;
    }


    [SerializeField] private TMPro.TMP_InputField _textInput;
    [SerializeField] private TextAsset _textsFile;
    [SerializeField] private TextMeshProUGUI _textArea;


    private TextList _texts;
    private string _typedText = "";

    private void OnEnable()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput += OnTextInput;
        //_textInput.onValueChanged.AddListener(doTextCheck);
    }

    private void OnDisable()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput -= OnTextInput;
        //_textInput.onValueChanged.RemoveListener(doTextCheck);
    }

    private void OnTextInput(char c)
    {
        if (c == '\b')
        {
            if (_typedText.Length > 0)
                _typedText = _typedText.Substring(0, _typedText.Length - 1);

        } else if (!char.IsControl(c))
        {
            _typedText += c;
        }
        doTextCheck(_typedText);
    }

    private void doTextCheck(string inputText)
    {
        string originalText = _texts.texts[0].body;
        string finalText = "<color=green>";
        int i;
        bool mistake = false;
        for (i = 0; i < inputText.Length; i++)
        {
            if (inputText[i] == originalText[i])
            {
                if (mistake && inputText[i-1] == ' ')
                {
                    finalText += "</color>";
                    mistake = false;
                }
            }
            else if (!mistake)
            {
                mistake = true;
                finalText += "<color=red>";
            }

            finalText += originalText[i];
        }

        if (mistake) finalText += "</color>";
        finalText += "</color>";
        finalText += originalText.Substring(i);
        _textArea.text = finalText;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_textsFile != null)
        {
            _texts = JsonUtility.FromJson<TextList>(_textsFile.text);
            _textArea.text = _texts.texts[0].body;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
