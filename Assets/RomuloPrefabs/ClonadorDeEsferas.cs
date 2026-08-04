using UnityEngine;

public class ClonadorDeEsferas : MonoBehaviour
{
    [Header("Variáveis internas")]
    float contadorTempo;

    [Header("Prefabs")]
    [Tooltip("Arrastar aqui Prefab Bola")]
    [SerializeField] GameObject prefabBola;

    [Header("Configuração do Spawn")]
    [Tooltip("Largura máxima permitida para o spawn a partir do centro do gerador")]
    float larguraSpawn = 8.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        contadorTempo = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        contadorTempo += Time.deltaTime;
        if(contadorTempo >= 1.0f)
        {
            Instantiate(prefabBola, PosicaoAleatoria(), Quaternion.identity);
            contadorTempo = 0.0f;
        } // end if
    } // end Update

    Vector3 PosicaoAleatoria()
    {
        // 2. Sorteia um ponto de offset apenas no eixo X local
        float xAleatorioLocal = Random.Range(-larguraSpawn, larguraSpawn) / transform.localScale.x;

        // 3. Define a posição relativa ao centro do gerador (X deslocado, Y e Z zerados localmente)
        Vector3 posicaoLocal = new Vector3(xAleatorioLocal, 0f, 0f);

        // 4. Converte essa posição local para a coordenada real do mundo (global)
        Vector3 posicaoGlobal = transform.TransformPoint(posicaoLocal);

        return posicaoGlobal;
    } // end PosicaoAleatoria

} // end class
