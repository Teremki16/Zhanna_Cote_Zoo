using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI coinText;
    int coins = 0;

    public void AddCoins(int value = 1)
    {
        if (value > 0) coins += value;
    }

    private void LateUpdate()
    {
        coinText.SetText($"Ãðîø³: {coins}©");
    }
}
