using UnityEngine;

public class RescueMechanic : MonoBehaviour
{
    [SerializeField] private float rescueTime = 3f;

    private float timeInsideTrigger = 0f;
    private bool isResolved = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isResolved || !other.CompareTag("Player")) return;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isResolved || !other.CompareTag("Player")) return;

        timeInsideTrigger += Time.deltaTime;
        if (timeInsideTrigger >= rescueTime)
        {
            HandleRescue();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isResolved || !other.CompareTag("Player")) return;

        timeInsideTrigger = 0f;
    }

    private void HandleRescue()
    {
        if (isResolved) return;

        isResolved = true;
        GameManager.Instance.IncrementRescued();
        GetComponent<LifeTime>().MarkAsResolved();
        Destroy(gameObject);
    }
}