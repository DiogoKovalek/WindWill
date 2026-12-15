using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlerMiniGamePanel : MonoBehaviour
{
    [Header("Position Tablet")]
    [SerializeField] private RectTransform hidePositionTablet;
    [SerializeField] private RectTransform screenPositionTablet;
    [Header("Time")]
    [SerializeField] private float timeToMoveTablet;
    [Header("Tablet")]
    [SerializeField] private RectTransform Tablet;
    

    private Coroutine moveCoroutine = null;

    void Start() {
        Tablet.anchoredPosition = hidePositionTablet.anchoredPosition;
        Tablet.gameObject.SetActive(false);
    }

    /// <summary>
    /// Inicia a tela de Mini Game
    /// </summary>
    private void startMiniGame(){
        //Garantir que esteja escondido no inicio
        Tablet.anchoredPosition = hidePositionTablet.anchoredPosition; 
        Tablet.gameObject.SetActive(true);
        moveCoroutine ??= StartCoroutine(moveTabletAtPoint(screenPositionTablet.anchoredPosition));
    }
    /// <summary>
    /// Finaliza a tela de Mini Game
    /// </summary>
    private void endMiniGame() {
        //Garantir que esteja amostra no inicio
        Tablet.anchoredPosition = screenPositionTablet.anchoredPosition;
        moveCoroutine ??= StartCoroutine(moveTabletAtPoint(hidePositionTablet.anchoredPosition));
    }

    private IEnumerator moveTabletAtPoint(Vector2 position) {
        Vector2 initialPosition = Tablet.anchoredPosition;
        for(float t = 0; t < timeToMoveTablet; t += Time.deltaTime) {
            Tablet.anchoredPosition = Vector2.Lerp(initialPosition, position, t/timeToMoveTablet);
            yield return null;
        }
        Tablet.anchoredPosition = position;
        moveCoroutine = null;
    }

    void Update() {
        //Para testes
        if (Input.GetKeyDown(KeyCode.E)) {
            startMiniGame();
        }
        if (Input.GetKeyDown(KeyCode.R)) {
            endMiniGame();
        }
    }

    #region EVENTS 
    public void OnOpenMiniGameTablet() {
        startMiniGame();
    }
    #endregion
}

public enum MINI_GAME {
    ENERGY_LINES
}