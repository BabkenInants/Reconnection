using System.Collections;
using UnityEngine;

public class ServerBlock : MonoBehaviour
{
    [SerializeField] private SpriteRenderer leftTop;
    [SerializeField] private SpriteRenderer rightTop;
    [SerializeField] private SpriteRenderer leftBottom;
    [SerializeField] private SpriteRenderer rightBottom;
    [SerializeField] private Sprite[] leftTopSprites;
    [SerializeField] private Sprite[] rightTopSprites;
    [SerializeField] private Sprite[] leftBottomSprites;
    [SerializeField] private Sprite[] rightBottomSprites;
    [SerializeField] private float minTime;
    [SerializeField] private float maxTime;

    private void OnEnable()
    {
        leftTop.gameObject.SetActive(true);
        rightTop.gameObject.SetActive(true);
        leftBottom.gameObject.SetActive(true);
        rightBottom.gameObject.SetActive(true);
        StartCoroutine(SpriteShuffler(leftTop, leftTopSprites));
        StartCoroutine(SpriteShuffler(rightTop, rightTopSprites));
        StartCoroutine(SpriteShuffler(leftBottom, leftBottomSprites));
        StartCoroutine(SpriteShuffler(rightBottom, rightBottomSprites));
    }

    IEnumerator SpriteShuffler(SpriteRenderer renderer, Sprite[] sprites)
    {
        while (true)
        {
            renderer.sprite = sprites[Random.Range(0, sprites.Length)];
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));
        }
    }
}