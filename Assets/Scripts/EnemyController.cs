using System.Collections;
//using UnityEditor.Build.Content;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Sprite[] enemySprites;
    private Sprite newSprite;
    private float enemySpeed;
    public NewMonoBehaviourScript gameManager;
    public PlayerInput playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        newSprite = enemySprites[Random.Range(0, enemySprites.Length)];
        enemySpeed = Random.Range(3, 8);
        gameObject.GetComponent<SpriteRenderer>().sprite = newSprite;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            playerController.PlayHitClip();
        }

        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "BackWall")
        {
            playerController.PlayDamageClip();
            gameManager.DecreaseLives();
            StartCoroutine(StopEnemy());
        }
    }

    private IEnumerator StopEnemy()
    {
        gameObject.SetActive(false);
        yield return new WaitForSeconds(Random.Range(2,5));
        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right * Time.deltaTime * -enemySpeed;
    }
}