using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MiniGameTeste : BehaviorMiniGame {
    [SerializeField] private TextMeshProUGUI text;
    private int num = 256;
    protected override void OnResetAtributes() {
        num--;
        text.SetText(num.ToString());
    }
}
