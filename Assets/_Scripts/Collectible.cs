using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Ищем менеджер и добавляем очки
            FindObjectOfType<UIManager>().AddScore(1);
            Destroy(gameObject);
        }
    }
}