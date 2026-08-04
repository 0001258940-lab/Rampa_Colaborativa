using Unity.VisualScripting;
using UnityEngine;

public class MovimentoPlayer : MonoBehaviour
{
    #region Movimentação
    [Header ("VELOCIDADE DO PLAYER")]
    [Range(1f, 10f)]

    public float velocidade = 5f;
    private Rigidbody rb;

    void Start()
    {
         rb = GetComponent<Rigidbody>();
    }

    
    void Update()
    {

        float movimentox = Input.GetAxisRaw("Horizontal");

        Vector3 movimento = new Vector3(movimentox, 0f, 0f);

        transform.Translate (movimento * velocidade * Time.deltaTime);

    }
    #endregion
    #region Excluir Player
    public void OnCollisionEnter(Collision other)
    { 
        if (other.gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    
    }
    #endregion
}
