using UnityEngine;
using TMPro; // Necessário para controlar o texto novo da Unity

public class GerenciadorPontos : MonoBehaviour
{
    public TextMeshProUGUI campoTexto; // Arraste o objeto 'TextoPontos' aqui no Inspector
    private float pontos = 0f;

    void Update()
    {
        // O truque do contrato: Procura na cena inteira por um objeto com a Tag "Player"
        GameObject jogador = GameObject.FindGameObjectWithTag("Player");

        if (jogador != null)
        {
            // Se o jogador existir, soma pontos por segundo
            pontos += Time.deltaTime * 10f;
            campoTexto.text = "Pontos: " + (int)pontos;
        }
        else
        {
            // Se o jogador sumiu (foi destruído), é Game Over!
            campoTexto.text = "GAME OVER!\nPontos: " + (int)pontos;
        }
    }
}
