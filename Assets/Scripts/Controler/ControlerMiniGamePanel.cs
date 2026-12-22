using System;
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
    [SerializeField] private RectTransform tablet;
    [Header("Dicionário de MiniGames")]
    [SerializeField] private GameObject objDictMiniGames;
    private Dictionary<MINI_GAME, BehaviorMiniGame> dictMiniGames = new Dictionary<MINI_GAME, BehaviorMiniGame>();


    private Coroutine moveCoroutine = null;
    private bool isMiniGameRuning = false;
    private BehaviorMiniGame miniGameRunning;

    void Awake() {
        // Popular dicionário
        foreach(Transform filho in objDictMiniGames.transform) {
            //Pega o BehaviourMiniGame do Objeto filho
            BehaviorMiniGame bhMG;
            try {
                bhMG = filho.GetComponent<BehaviorMiniGame>();
            }
            catch {
                Debug.LogWarning("Um painel dentro de Minigames não tem o BehaviourMiniGame : nome -> " + filho.name);
                continue; // Evita travar
            }
            // Insere em um dicionário
            try {
                dictMiniGames.Add(bhMG.miniGame, bhMG);
                bhMG.gameObject.SetActive(false);
            }
            catch {
                Debug.LogWarning("Existem chaves repetidas, conflito com a inserção :" + bhMG.gameObject.name + " E o objeto dentro do dicionário :" + dictMiniGames[bhMG.miniGame].gameObject.name);
            }
            
        }
    }

    void Start() {
        tablet.anchoredPosition = hidePositionTablet.anchoredPosition;
        tablet.gameObject.SetActive(false);
    }

    /// <summary>
    /// Inicia a tela de Mini Game
    /// </summary>
    private void startMiniGame(MINI_GAME miniGame){
        //Verifica se já existe Mini Game rodando
        if(isMiniGameRuning) return; 
        isMiniGameRuning = true;
        //Verifica se existe o Mini Game
        if(dictMiniGames[miniGame] == null) return;
        miniGameRunning = dictMiniGames[miniGame];
        //Garantir que esteja escondido no inicio
        tablet.gameObject.SetActive(true);
        tablet.anchoredPosition = hidePositionTablet.anchoredPosition; 
        moveCoroutine ??= StartCoroutine(moveTabletAtPoint(screenPositionTablet.anchoredPosition, () => miniGameRunning.StartMiniGame()));
    }
    /// <summary>
    /// Finaliza a tela de Mini Game
    /// </summary>
    private void endMiniGame(bool isComplete) {
        //Verifica se existe Mini Game rodando
        if(!isMiniGameRuning) return; 
        //Garantir que esteja amostra no inicio
        tablet.gameObject.SetActive(true);
        tablet.anchoredPosition = screenPositionTablet.anchoredPosition;
        moveCoroutine ??= StartCoroutine(moveTabletAtPoint(hidePositionTablet.anchoredPosition, 
        () => {
            tablet.gameObject.SetActive(false); 
            isMiniGameRuning = false;
            }
        ));
    }

    private IEnumerator moveTabletAtPoint(Vector2 position, Action executeUponComplete = null) {
        Vector2 initialPosition = tablet.anchoredPosition;
        for(float t = 0; t < timeToMoveTablet; t += Time.deltaTime) {
            tablet.anchoredPosition = Vector2.Lerp(initialPosition, position, t/timeToMoveTablet);
            yield return null;
        }
        tablet.anchoredPosition = position;
        moveCoroutine = null;
        executeUponComplete?.Invoke();
    }

    void Update() {
        //Para testes
        if (Input.GetKeyDown(KeyCode.E)) {
            startMiniGame(MINI_GAME.TESTE);
        }
        if (Input.GetKeyDown(KeyCode.R)) {
            Debug.Log("Finalizou");
            endMiniGame(false);
        }
        if (Input.GetKeyDown(KeyCode.T)) {
            Debug.Log("Quebrou");
            endMiniGame(true);
        }
    }

    #region EVENTS 
    public void OnOpenMiniGameTablet() {
        startMiniGame(MINI_GAME.TESTE);
    }
    #endregion
}

