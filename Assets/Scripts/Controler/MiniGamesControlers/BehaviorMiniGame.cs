using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BehaviorMiniGame : MonoBehaviour
{
    // ===============
    // /!\ ATENÇÃO /!\
    // ===============
    // Cuidado ao alterar esse arquivo, ele é herdado por varias outras classes
    // Se prescisar de alteração é mais seguro criar um novo método

    public MINI_GAME miniGame;
    private bool isSetado = false;



    #region METODOS DE CONTROLE
    /// <summary>
    /// Inicia o MiniGame
    /// </summary>
    public void StartMiniGame() {
        gameObject.SetActive(true);
        // Apenas Garante que não haja minigame com cache antigo
        if(!isSetado) resetAtriutes();
        isSetado = false;
    }
    /// <summary>
    /// Finaliza o MiniGame
    /// </summary>
    protected void FinishMinigame() {
        if(!isSetado) resetAtriutes();
        gameObject.SetActive(false);

        //Envia comando que concluiu corretamente o MiniGame
    }
    /// <summary>
    /// Interrompe a execução do MiniGame, porém o MiniGame não foi concluido
    /// </summary>
    public void BreakMinigame() {
        if(!isSetado) resetAtriutes();
        gameObject.SetActive(false);
    }
    /// <summary>
    /// Serve para setar o jogo ao estado básico, insira os valores que devem ser resetados para os MiniGames iniciarem
    /// do inicio
    /// </summary>
    private void resetAtriutes() {
        isSetado = true;
        OnResetAtributes();
    }

    /// <summary>
    /// Metodo abstrato que implementa na classe, serve para poder resetar os atributos, use ele parecido como um start
    /// </summary>
    protected abstract void OnResetAtributes();

    #endregion
}

public enum MINI_GAME {
    TESTE
}
